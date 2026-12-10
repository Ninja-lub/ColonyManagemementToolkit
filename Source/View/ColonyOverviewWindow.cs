using UnityEngine;
using Verse;
using RimWorld;

namespace ColonyManagementToolkit
{
	public class ColonyOverviewWindow : MainTabWindow
	{
		private ColonyStatistics statistiques = new ColonyStatistics();
		public override Vector2 InitialSize => new Vector2(500f, 400f);

		public override void DoWindowContents(Rect inRect)
		{
			statistiques.Update();
			
			Text.Font = GameFont.Medium;
			Widgets.Label( new Rect(0f, 0f, 300f, 40f), "Vue d'ensemble de la colonie");

			Text.Font = GameFont.Small;

			Widgets.Label( new Rect(40f, 40f, 300f, 40f), "Nombre de colons : " + statistiques.NombreColons);
			Widgets.Label( new Rect(40f, 80f, 300f, 40f), "Nombre de prisonniers : " + statistiques.NombrePrisonniers);
		}
	}
}	