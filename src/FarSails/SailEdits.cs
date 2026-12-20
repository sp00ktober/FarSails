using System;
using System.Linq;
using ShaderLoader.Edits;

namespace FarSails;

// DysonSwarm.DrawPost draws the far sails without a mesh, yet their vertex program reads vertex data. Direct3D gives zero
// for it; Apple's D3DMetal refuses the draw. The edit writes that zero into the program, so it reads none.
public static class SailEdits
{
    public const string Shader = "VF Shaders/Dyson Sphere/Solar Sail Inst (Far)";

    public static EditSet Set() => new EditSet("farsails", Shader).Edit(program => program.Is(Stage.Vertex), ZeroVertexData);

    private static void ZeroVertexData(Program program)
    {
        var vertexData = program.Values(ValueKind.Interpolant)
            .Where(value => !value.Leaves.Single().StartsWith("SV_", StringComparison.OrdinalIgnoreCase)).ToList();
        foreach (var value in vertexData)
            value.Replace("0");
        program.RequireCovered(vertexData.SelectMany(value => value.Leaves).Distinct().ToArray());
    }
}
