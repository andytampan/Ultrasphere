using Quintessential;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using PartType = class_139;
using Permissions = enum_149;
using Texture = class_256;


namespace Ultrasphere;

public class Ultrasphere : QuintessentialMod
{
    public const string SpawnerPermission = "Ultrasphere:Spawner";
    public const string MatterizerPermission = "Ultrasphere:Matterizer";

    public override void Load()
    {
        Logger.Log("MAKE SURE I AM SANE (Ultrasphere)");

    }

    public override void PostLoad()
    {

    }
    public override void LoadPuzzleContent()

    {

        UltrasphereGlyph.AddGlyph();
        UltrasphereProxy.AddAtom();
        QApi.AddPuzzlePermission(SpawnerPermission, "Ultrasphere Glyph", "Ultrasphere");
        QApi.AddPuzzlePermission(MatterizerPermission, "Matterizer", "Ultrasphere");

    }
    public override void Unload()
    {
        // Blank
    }
}