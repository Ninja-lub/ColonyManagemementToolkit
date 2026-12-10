using UnityEngine;
using Verse;

namespace ColonyManagementToolkit
{
    public class ColonyManagementToolkitMod : Mod
    {
        public ColonyManagementToolkitMod(ModContentPack content) : base(content)
        {
            Log.Message("[ColonyManagementToolkit] Mod chargé !");
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            
        }
    }
}
