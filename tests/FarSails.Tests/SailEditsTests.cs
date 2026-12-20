using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShaderLoader;
using ShaderLoader.Edits;

namespace FarSails.Tests;

// The edit on the shader of the installed game (GameDir).
[TestClass]
public class SailEditsTests
{
    private static ShaderBuilder _builder;

    [ClassInitialize]
    public static void Open(TestContext _)
    {
        var game = Environment.GetEnvironmentVariable("GameDir");
        if (string.IsNullOrEmpty(game))
            return;
        var template = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "shaderloader-template.bundle"));
        _builder = new ShaderBuilder(Path.Combine(game, "DSPGAME_Data"), template);
    }

    [TestInitialize]
    public void RequireGame()
    {
        if (_builder == null)
            Assert.Inconclusive("GameDir is not set");
    }

    [ClassCleanup]
    public static void Close() => _builder?.Dispose();

    // Fails once the game's shader no longer reads vertex data: then this mod is not needed any more.
    [TestMethod]
    public void GameShaderReadsVertexData()
    {
        var read = new List<string>();
        Vertex(Set(p => read.AddRange(p.Values(ValueKind.StageInput).SelectMany(v => v.Leaves))));
        Assert.IsTrue(read.Any(name => !name.StartsWith("SV_", StringComparison.OrdinalIgnoreCase)), string.Join(", ", read));
    }

    [TestMethod]
    public void EditOnlyZeroesVertexData()
    {
        string[] game = Vertex(Set(_ => { })), edited = Vertex(SailEdits.Set());
        int kept = 0;
        var added = new List<string>();
        foreach (var line in edited)
        {
            if (kept < game.Length && line == game[kept])
                kept++;
            else
                added.Add(line);
        }
        Assert.AreEqual(game.Length, kept, "a line of the game's program is gone");
        Assert.AreNotEqual(0, added.Count);
        foreach (var line in added)
            StringAssert.Matches(line, new(@"^v\d+\.[xyzw]+ = float\(0\);$"));
    }

    private static EditSet Set(Action<Program> edit) => new EditSet("test", SailEdits.Shader).Edit(p => p.Is(Stage.Vertex), edit);

    // The lines of the one program the set changes, which must be the vertex program.
    private static string[] Vertex(EditSet set)
    {
        var program = _builder.Edit(SailEdits.Shader, set).Single();
        Assert.AreEqual("vs", program.Source.Stage);
        return program.Hlsl.Split('\n').Select(line => line.Trim()).ToArray();
    }
}
