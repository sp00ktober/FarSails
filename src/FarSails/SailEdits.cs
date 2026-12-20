using System;
using System.Linq;
using ShaderLoader.Edits;

namespace FarSails;

// DysonSwarm.DrawPost draws the far sails without a mesh, yet their vertex program reads vertex data. Direct3D gives zero
// for it; Apple's D3DMetal refuses the draw. The edit writes that zero into the program, so it reads none.
public static class SailEdits
{
    public const string Shader = "VF Shaders/Dyson Sphere/Solar Sail Inst (Far)";

    public static EditSet Set() => new EditSet("farsails", Shader).Edit(p => p.Is(Stage.Vertex), ZeroVertexData);

    private static void ZeroVertexData(Program p)
    {
        var read = p.Values(ValueKind.Interpolant).Where(v => !v.Leaves.Single().StartsWith("SV_", StringComparison.OrdinalIgnoreCase));
        foreach (var value in read)
            value.Replace("0");
        p.Covers(read.SelectMany(v => v.Leaves).Distinct().ToArray());
    }
}
