using UnityEngine;
using Verse;
using RimWorld;

namespace ColonyManagementToolkit
{
	public class ColonyOverviewWindow : MainTabWindow
	{
		public override Vector2 InitialSize => new Vector2(500f, 400f);

		public override void DoWindowContents(Rect inRect)
		{
			Text.Font = GameFont.Medium;
			Widgets.Label( new Rect(0f, 0f, 300f, 40f), "Vue d'ensemble de la colonie");

			Text.Font = GameFont.Small;

			if ( Find.CurrentMap == null )
			{
				Widgets.Label( new Rect(0f, 50f, 400f, 30f), "Aucune carte disponible.");
				return;
			}

			int nombreColons = Find.CurrentMap.mapPawns.FreeColonists.Count; // Recupere le nombre de colons sur la map ( pas prisonnier pas esclaves pas randoms ) 
			Widgets.Label( new Rect(0f, 50f, 400f, 30f), "Nombre de colons      : " + nombreColons );

			int nombrePrisonniers = Find.CurrentMap.mapPawns.PrisonersOfColony.Count;
			Widgets.Label( new Rect(0f, 50f, 400f, 30f), "Nombre de prisonniers : " + nombrePrisonniers );
		}
	}
}	