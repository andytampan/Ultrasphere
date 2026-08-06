using MonoMod.RuntimeDetour;
using Quintessential;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using YamlDotNet.Core.Tokens;
using PartType = class_139;
using Permissions = enum_149;
using Texture = class_256;

namespace Ultrasphere;

public class UltrasphereGlyph
{

    public static PartType UltrasphereSpawner;
    public static PartType Matterizer;
    public static PartType Ultrabonder;


    public static Texture bowl = class_238.field_1989.field_90.field_170;

    public static Texture ultrasphereBase = Brimstone.API.GetTexture("textures/parts/ultrasphere/UltrasphereGlyph/base");
    public static Texture ultrasphereHighRing = Brimstone.API.GetTexture("textures/parts/ultrasphere/UltrasphereGlyph/high_ring");
    public static Texture ultrasphereLowRing = Brimstone.API.GetTexture("textures/parts/ultrasphere/UltrasphereGlyph/low_ring");

    public static Texture matterizerBase = Brimstone.API.GetTexture("textures/parts/ultrasphere/Matterizer/base");
    public static Texture matterizerRing = Brimstone.API.GetTexture("textures/parts/ultrasphere/Matterizer/input_ring");
    public static Texture matterizerBond = Brimstone.API.GetTexture("textures/parts/ultrasphere/Matterizer/input_bond");

    public static Texture ultrabonderBase = Brimstone.API.GetTexture("textures/parts/ultrasphere/Ultrabonder/base");
    public static Texture ultrabonderBond= Brimstone.API.GetTexture("textures/parts/ultrasphere/Ultrabonder/bonder_bond_cylinder");
    public static Texture ultrabonderRing = Brimstone.API.GetTexture("textures/parts/ultrasphere/Ultrabonder/bonder_ring");


    public static HexIndex frontUp = new(0, 1);
    public static HexIndex backUp = new(-1, 1);
    public static HexIndex middle = new(0,0);
    public static HexIndex front = new(1, 0);
    public static HexIndex fronter = new(2, 0);
    public static HexIndex back = new(-1, 0);
    public static HexIndex frontDown = new(1, -1);
    public static HexIndex backDown = new(0, -1);

    public static HexIndex[] outerHexes = new HexIndex[]
            {
               frontUp,
               backUp,
               back,
               backDown,
               frontDown,
               front,
             };
    public static void AddGlyph()
    {
        UltrasphereSpawner = new()
        {
            field_1528 = "ultrasphere-spawner", // ID
            field_1529 = class_134.method_253("Ultrasphere Glyph", string.Empty), // Name
            field_1530 = class_134.method_253("Ultrasphere can be obtained via this glyph, albeit only one. Which allows the usage of several glyph", string.Empty), // Description
            field_1531 = 30, // Cost
            field_1539 = true, // Is a glyph
            field_1549 = bowl, // Shadow/glow
            field_1550 = class_238.field_1989.field_97.field_373,// Stroke/outline
            field_1547 = bowl, // Panel icon
            field_1548 = bowl, // Hovered panel icon
            field_1540 = new HexIndex[]
             {
                  
               frontUp,
               backUp,
               front,
               middle,
               back,
               frontDown,
               backDown,
              },
            field_1551 = Permissions.None,
            CustomPermissionCheck = perms => perms.Contains(Ultrasphere.SpawnerPermission)
            

        };


        QApi.AddPartType(UltrasphereSpawner, static (part, pos, editor, renderer) =>
        {
            renderer.method_523(ultrasphereBase, Vector2.Zero, new Vector2(123f, 120f), 0f);
            renderer.method_528(ultrasphereLowRing, middle, Vector2.Zero);
            renderer.method_528(ultrasphereHighRing, middle, Vector2.Zero);
            renderer.method_528(bowl, middle, Vector2.Zero);
        });
        QApi.AddPartTypeToPanel(UltrasphereSpawner, true);

        Matterizer = new()
        {
            field_1528 = "ultrasphere-matterizer", // ID
            field_1529 = class_134.method_253("Matterizer", string.Empty), // Name
            field_1530 = class_134.method_253("Need ultrasphere to work, generating", string.Empty), // Description
            field_1531 = 30, // Cost
            field_1539 = true, // Is a glyph
            field_1549 = bowl, // Shadow/glow
            field_1550 = class_238.field_1989.field_97.field_373,// Stroke/outline
            field_1547 = bowl, // Panel icon
            field_1548 = bowl, // Hovered panel icon
            field_1540 = new HexIndex[]
             {

               frontUp,
               backUp,
               front,
               middle,
               back,
               frontDown,
               backDown,
              },
            field_1551 = Permissions.None,
            CustomPermissionCheck = perms => perms.Contains(Ultrasphere.MatterizerPermission)


        };

        QApi.AddPartType(Matterizer, static (part, pos, editor, renderer) =>
        {

            renderer.method_523(matterizerBase, Vector2.Zero, new Vector2(123f, 120f), 0f);

            renderer.method_528(bowl, middle, Vector2.Zero);

            foreach (var i in outerHexes)
            {
                renderer.method_528(matterizerRing, i, new Vector2());
            }

            for (var i = 1; i < 4; i++)
            {
                renderer.method_522(matterizerBond, new Vector2(18, 90), (float)Math.PI * i / 3 * 2);
            }
            class_236 uco = editor.method_1989(part, pos);
            float time = editor.method_504();
            Molecule risingQuicksilver = Molecule.method_1122(Brimstone.API.VanillaAtoms.salt, Brimstone.API.VanillaAtoms.salt);
            
            
            bool blocked = false;
            foreach (var i in outerHexes)
            {
                foreach (Molecule m in editor.method_507().method_483())
                {
                    if (m.method_1100().TryGetValue(part.method_1184(i), out Atom _))
                    {
                        blocked = true;
                        break;
                    }
                }
            }
            bool ultrasphereActivated = false;
            foreach (Molecule m in editor.method_507().method_483())
            {
                if (m.method_1100().TryGetValue(part.method_1184(middle), out Atom _))
                {
                    ultrasphereActivated = true;
                    break;
                }
            }

            Vector2 offset(HexIndex Hex)
            {
                return uco.field_1984 + class_187.field_1742.method_492(Hex).Rotated(uco.field_1985);
            }

            

            if (!blocked && ultrasphereActivated)
            {
                Editor.method_925(risingQuicksilver, offset(backDown), new HexIndex(0, 0), (float)Math.PI * 0 + uco.field_1986, 1f, time, 1f, false, null);
                Editor.method_925(risingQuicksilver, offset(back), new HexIndex(0, 0), (float)Math.PI * 1 / 3 + uco.field_1986, 1f, time, 1f, false, null);
                Editor.method_925(risingQuicksilver, offset(frontUp), new HexIndex(0, 0), (float)Math.PI * -1 / 3 + uco.field_1986, 1f, time, 1f, false, null);
            }
        });
        QApi.AddPartTypeToPanel(Matterizer, false);


        Ultrabonder = new()
        {
            field_1528 = "ultrasphere-ultrabonder", // ID
            field_1529 = class_134.method_253("Matterizer", string.Empty), // Name
            field_1530 = class_134.method_253("Need ultrasphere to work, generating", string.Empty), // Description
            field_1531 = 30, // Cost
            field_1539 = true, // Is a glyph
            field_1549 = bowl, // Shadow/glow
            field_1550 = class_238.field_1989.field_97.field_373,// Stroke/outline
            field_1547 = bowl, // Panel icon
            field_1548 = bowl, // Hovered panel icon
            field_1540 = new HexIndex[]
             {
               fronter,
               frontUp,
               backUp,
               front,
               middle,
               back,
               frontDown,
               backDown,
              },
            field_1551 = Permissions.None,
            CustomPermissionCheck = perms => perms.Contains(Ultrasphere.MatterizerPermission)
        };
        QApi.AddPartType(Ultrabonder, static (part, pos, editor, renderer) =>
        {
            renderer.method_523(ultrabonderBase, Vector2.Zero, new Vector2(123f, 120f), 0f);
            for (var i = 0; i < 7; i++) renderer.method_522(ultrabonderBond, new(14f, 80f), (float)Math.PI / 3 * i);
            for (var i = 0; i < 7; i++) renderer.method_522(ultrabonderBond, new(-28f, 11f), (float)Math.PI / 3 * i);
            foreach (var i in outerHexes) renderer.method_528(ultrabonderRing, i, new Vector2());
            renderer.method_528(ultrabonderRing, middle, new Vector2());
            renderer.method_528(ultrabonderRing, fronter, new Vector2());
            
        });

        QApi.AddPartTypeToPanel(Ultrabonder, false);
        QApi.RunAfterCycle(PartBehaviour);
            }
        public static void PartBehaviour(Sim sim, bool first)

    {
        SolutionEditorBase seb = sim.field_3818;
        Dictionary<Part, PartSimState> pss = sim.field_3821;
        List<Part> parts = seb.method_502().field_3919;
        
        foreach (var part in parts) {
            if (part.method_1159() == Matterizer)
            {
                if (!first) { 
                bool blocked = false;
                foreach (var i in outerHexes)
                {
                    if (sim.FindAtomRelative(part, i).method_99(out AtomReference _))
                    {
                        blocked = true;

                        break;
                    };

                }
                if (sim.FindAtomRelative(part, middle).method_99(out AtomReference ultrasphere) && !blocked)
                {
                    foreach (var i in outerHexes)

                    {
                        Brimstone.API.AddAtom(sim, part, i, Brimstone.API.VanillaAtoms.salt);
                    }
                    Brimstone.API.JoinMoleculesAtHexes(sim, part, backDown, frontDown);
                    Brimstone.API.AddBond(sim, part, backDown, frontDown, enum_126.Standard, true, false);
                    Brimstone.API.JoinMoleculesAtHexes(sim, part, back, backUp);
                    Brimstone.API.AddBond(sim, part, back, backUp, enum_126.Standard, true, false);
                    Brimstone.API.JoinMoleculesAtHexes(sim, part, front, frontUp);
                    Brimstone.API.AddBond(sim, part, front, frontUp, enum_126.Standard, true, false);
                    pss[part].field_2728 = true;
                }
                }

            } else if (part.method_1159() == Ultrabonder)
            {
                if (sim.FindAtomRelative(part, fronter).method_99(out AtomReference ultrasphere))
                {
                    foreach (HexIndex hex in outerHexes)
                    {
                        
                        Brimstone.API.JoinMoleculesAtHexes(sim, part, middle, hex);
                        
                        Brimstone.API.AddBond(sim, part, middle, hex, enum_126.Standard);
                    }

                   

                    for (int i = 0; i < 6; i++) {
                        if (i == 5)
                        {
                            
                            Brimstone.API.JoinMoleculesAtHexes(sim, part, outerHexes[i], outerHexes[0]);
                            Brimstone.API.AddBond(sim, part, outerHexes[i], outerHexes[0], enum_126.Standard);
                            break;
                        }
                        Logger.Log(i);
                        Brimstone.API.JoinMoleculesAtHexes(sim, part, outerHexes[i], outerHexes[i + 1]);
                        Brimstone.API.AddBond(sim, part, outerHexes[i], outerHexes[i + 1], enum_126.Standard);
                    }
                }
            }
        }

    }

    

}