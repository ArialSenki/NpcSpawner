using System; using System.IO; using System.Linq; using System.Reflection; using System.Runtime.Loader; using System.Collections.Generic;
// Read only. Two modes (MSB_MODE):
//  - "msb" (default): every MSB of the packed game -> MSB_OUT: map, NpcParamId, ThinkParamId, part name,
//    model, CharaInitParamId, EntityId (the last two added for NPC Spawner 1.1; tools/zones.py reads the first five).
//  - "params": regulation.bin's NpcParam (fields below, with Smithbox's paramdef in MSB_DEFS) -> MSB_OUT, and
//    every NpcName text of the English message files -> MSB_NAMES.
var dir = AppContext.BaseDirectory;
AssemblyLoadContext.Default.Resolving += (c, n) => { var p = Path.Combine(dir, n.Name + ".dll"); return File.Exists(p) ? c.LoadFromAssemblyPath(p) : null; };
Assembly A(string n) => AssemblyLoadContext.Default.LoadFromAssemblyName(new AssemblyName(n));
var io = A("Andre.IO"); var core = A("Andre.Core"); var sf = A("Andre.SoulsFormats");
var vfsT = io.GetType("Andre.IO.VFS.ArchiveBinderVirtualFileSystem");
var gameT = core.GetType("Andre.Core.Game");
var er = Enum.GetNames(gameT).First(x => x == "ER");
var game = Environment.GetEnvironmentVariable("MSB_GAME");
dynamic vfs = vfsT.GetMethod("FromGameFolder").Invoke(null, new object[] { game, Enum.Parse(gameT, er) });
var mode = Environment.GetEnvironmentVariable("MSB_MODE") ?? "msb";

// A static Read(Memory<byte>) or Read(byte[]) of a SoulsFormats type.
object ReadAs(string type, byte[] data) {
  var t = sf.GetType(type);
  var ms = t.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy).Where(m => m.Name == "Read" && m.GetParameters().Length == 1).ToList();
  var mem = ms.FirstOrDefault(m => m.GetParameters()[0].ParameterType == typeof(Memory<byte>));
  if (mem != null) return mem.Invoke(null, new object[] { new Memory<byte>(data) });
  return ms.First(m => m.GetParameters()[0].ParameterType == typeof(byte[])).Invoke(null, new object[] { data });
}
byte[] Bytes(object b) => b is byte[] a ? a : b is Memory<byte> m ? m.ToArray() : ((ReadOnlyMemory<byte>)b).ToArray();

if (mode == "msb") {
  var names = ((IEnumerable<string>)vfs.GetFileNamesWithExtensions("/map/mapstudio", new[] { ".msb.dcx" })).ToList();
  Console.WriteLine($"{names.Count} msb files");
  var rows = new List<string>(); int fail = 0;
  foreach (var n in names) {
    try {
      Memory<byte> data = vfs.ReadFileOrThrow(n);
      dynamic m = ReadAs("SoulsFormats.MSBE", data.ToArray());
      var map = Path.GetFileName(n).Replace(".msb.dcx", "");
      foreach (dynamic e in m.Parts.Enemies) rows.Add($"{map}\t{e.NPCParamID}\t{e.ThinkParamID}\t{e.Name}\t{e.ModelName}\t{e.CharaInitID}\t{e.EntityID}");
    } catch (Exception ex) { if (fail++ < 5) Console.WriteLine($"{n}: {(ex.InnerException ?? ex).GetType().Name} {(ex.InnerException ?? ex).Message}"); }
  }
  File.WriteAllLines(Environment.GetEnvironmentVariable("MSB_OUT"), rows);
  Console.WriteLine($"{rows.Count} enemies, {fail} failed");
} else {
  // NpcParam from regulation.bin.
  var util = sf.GetType("SoulsFormats.SFUtil");
  var dec = util.GetMethods().First(m => m.Name == "DecryptERRegulation" && m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType == typeof(string));
  dynamic bnd = dec.Invoke(null, new object[] { Path.Combine(game, "regulation.bin") });
  dynamic file = null;
  var paramName = Environment.GetEnvironmentVariable("MSB_PARAM") ?? "NpcParam";
  foreach (dynamic f in bnd.Files) if (((string)f.Name).EndsWith("/" + paramName + ".param") || ((string)f.Name).EndsWith("\\" + paramName + ".param")) file = f;
  dynamic param = ReadAs("SoulsFormats.PARAM", Bytes(file.Bytes));
  var defT = sf.GetType("SoulsFormats.PARAMDEF");
  var xml = defT.GetMethods(BindingFlags.Public | BindingFlags.Static).First(m => m.Name == "XmlDeserialize" && m.GetParameters()[0].ParameterType == typeof(string));
  var xargs = xml.GetParameters().Select((p, i) => i == 0 ? (object)Environment.GetEnvironmentVariable("MSB_DEFS") : (p.HasDefaultValue ? p.DefaultValue : (p.ParameterType == typeof(bool) ? (object)false : null))).ToArray();
  dynamic def = xml.Invoke(null, xargs);
  param.ApplyParamdef(def);
  var fields = new[] { "nameId", "teamType", "hp", "getSoul", "npcType", "isSoulGetByBoss", "roleNameId", "behaviorVariationId", "spEffectID0", "threatLv" }.Concat(Enumerable.Range(0, 32).Select(i => $"modelDispMask{i}")).ToArray();
  // MSB_ALLFIELDS=1: every field of the paramdef (to compare two rows).
  if (Environment.GetEnvironmentVariable("MSB_ALLFIELDS") == "1") {
    var all = new List<string>();
    foreach (dynamic fd in def.Fields) all.Add((string)fd.InternalName);
    fields = all.Where(n => !string.IsNullOrEmpty(n)).Distinct().ToArray();
  }
  var outRows = new List<string> { "id\t" + string.Join("\t", fields) };
  foreach (dynamic r in param.Rows) {
    var vals = fields.Select(f => { try { return Convert.ToString(r[f].Value); } catch { return ""; } });
    outRows.Add($"{r.ID}\t" + string.Join("\t", vals));
  }
  File.WriteAllLines(Environment.GetEnvironmentVariable("MSB_OUT"), outRows);
  Console.WriteLine($"{outRows.Count - 1} NpcParam rows");
  // NpcName texts of every English item message file (base game and DLCs).
  var names = new List<string> { "bnd\tid\ttext" };
  foreach (var bndName in new[] { "item.msgbnd.dcx", "item_dlc01.msgbnd.dcx", "item_dlc02.msgbnd.dcx" }) {
    try {
      Memory<byte> data = vfs.ReadFileOrThrow("/msg/engus/" + bndName);
      dynamic mb = ReadAs("SoulsFormats.BND4", data.ToArray());
      foreach (dynamic f in mb.Files) {
        string fn = f.Name;
        if (!fn.Contains("NpcName")) continue;
        dynamic fmg = ReadAs("SoulsFormats.FMG", Bytes(f.Bytes));
        foreach (dynamic e in fmg.Entries) if (!string.IsNullOrEmpty((string)e.Text)) names.Add($"{bndName}:{Path.GetFileName(fn)}\t{e.ID}\t{((string)e.Text).Replace("\t", " ").Replace("\n", " ")}");
      }
    } catch (Exception ex) { Console.WriteLine($"{bndName}: {(ex.InnerException ?? ex).Message}"); }
  }
  File.WriteAllLines(Environment.GetEnvironmentVariable("MSB_NAMES"), names);
  Console.WriteLine($"{names.Count - 1} NpcName texts");
}
