using MonoMod.RuntimeDetour;
using Quintessential;
using ReductiveMetallurgy;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using PartType = class_139;
using Permissions = enum_149;
using Texture = class_256;


namespace Ultrasphere;

public class UltrasphereProxy {

    public static MethodInfo PrivateMethod<T>(string method) => typeof(T).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);

    private static readonly LocString Error= class_134.method_253("There may not be more than one ultrasphere at once", string.Empty);

    public static AtomType Ultrasphere;

    private static IDetour hook_Sim_method_1828;
    private delegate void orig_Sim_method_1828(Sim sim);
    public static void AddAtom()
    {
        Ultrasphere = Brimstone.API.CreateCardinalAtom(
            ID: 66,
            modName: "Ultrasphere",
            name: "Ultrasphere",
            pathToBase: "textures/atoms/andytampan/ultrasphere/ultrasphere_base",
            pathToFog: "textures/atoms/andytampan/ultrasphere/ultrasphere_fog",
            pathToRim: "textures/atoms/andytampan/ultrasphere/ultrasphere_rimlight",
            pathToSymbol: "textures/atoms/andytampan/ultrasphere/ultrasphere_symbol",
            pathToShadow: "textures/atoms/andytampan/ultrasphere/ultrasphere_shadow"
            );

        QApi.AddAtomType( Ultrasphere );

        hook_Sim_method_1828 = new Hook(PrivateMethod<Sim>("method_1828"), OnSimMethod1828_SpawnScaffolds);

        QApi.RunAfterCycle(AtomBehaviour);

    }


    private static void AtomBehaviour(Sim sim, bool first)
    {
        
        SolutionEditorBase solutionEditor = sim.field_3818;
        List<Molecule> molecules = sim.field_3823;
        bool count = false;
        Vector2 ultra = Vector2.Zero;

        // this comment is a joke code ready to be used anytime
        //Vector2[] critteli= new Vector2[] { Vector2.Zero, Vector2.Zero, };
        // solutionEditor.method_518(0f, class_134.method_253("Van Berlo is watching. He does not approve", string.Empty), critteli);

        foreach (Molecule molecule in molecules)
        {
           IReadOnlyDictionary<HexIndex, Atom> atomsList= molecule.method_1100();

            if (!first) return;
            foreach (var atom in atomsList) {
                if (atom.Value.field_2275 == Ultrasphere && !count)
                {
                    count = true;
                    ultra = class_187.field_1742.method_492(atom.Key);
                }
                else if (atom.Value.field_2275 == Ultrasphere && count) {
                    var c = new Vector2[2]
                    {
                        ultra,
                        class_187.field_1742.method_492(atom.Key)
                };
                    solutionEditor.method_518(0f, Error, c);
                }
                }
            }
        }




    public static Atom tracker;
    public static Vector2 HexGraphicalOffset(HexIndex hex) => class_187.field_1742.method_492(hex);
    private static void OnSimMethod1828_SpawnScaffolds(orig_Sim_method_1828 orig, Sim sim)
    {
        orig(sim);
        if (sim.method_1818() == 0)//run once at the start of simulation, before arms execute grabs
        {
            foreach (var part in sim.field_3821)
            {
                if (part.Key.method_1159() == UltrasphereGlyph.UltrasphereSpawner )
                {
                   
                    Brimstone.API.AddAtom(sim, part.Key,  new HexIndex(0,0), Ultrasphere);
                    
                }
            }

        }
        if (sim.method_1818() % 5 == 0)
        {
            foreach (var molecule in sim.field_3823)
            {
                foreach (var atom in molecule.method_1100())
                {
                    if (atom.Value.field_2275 == Ultrasphere)
                    {
                        Texture[] disposalFlashAnimation = class_238.field_1989.field_90.field_240;
                        Vector2 animationPosition = class_187.field_1742.method_492(atom.Key + new HexIndex(1, 0));
                        var SEB = sim.field_3818;
                        SEB.field_3936.Add(new class_228(SEB, (enum_7)1, animationPosition, disposalFlashAnimation, 30f, Vector2.Zero, 0f));

                    }

                }
            }
        }
        
    }


}