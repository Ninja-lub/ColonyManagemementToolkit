using UnityEngine;
using Verse;
using RimWorld;

namespace ColonyManagementToolkit
{
	public class ColonyOverviewWindow : MainTabWindow
	{
		private ColonyStatistics statistiquesColonie = new ColonyStatistics();
		private PowerStatistics statistiquesEnergie = new PowerStatistics();
		public override Vector2 InitialSize => new Vector2(500f, 400f); // initalise une fenetre en bas de l'ecran 

		public override void DoWindowContents(Rect inRect)
		{
			statistiquesColonie.Update(); // recuperation des données calculées dans Core/statistics
			statistiquesEnergie.Update(); // recuperation des données calculées dans Core/statistics
			
			Text.Font = GameFont.Medium;
			Widgets.Label( new Rect(0f, 0f, 300f, 40f), "Vue d'ensemble de la colonie");

			Text.Font = GameFont.Small;

			Widgets.Label( new Rect(40f, 40f, 300f, 40f), "Nombre de colons      : " + statistiquesColonie.NombreColons);
			Widgets.Label( new Rect(40f, 60f, 300f, 40f), "Nombre de prisonniers : " + statistiquesColonie.NombrePrisonniers);

			Text.Font = GameFont.Medium;
			Widgets.Label( new Rect(0f, 100f, 300f, 40f), "Bilan energetique de la colonie");

			Text.Font = GameFont.Small;

			Color couleurPrecedente = GUI.color; //couleur de base

			GUI.color = Color.green;
			Widgets.Label(new Rect(0f, 125f, 300f, 40f), "Production   : " + statistiquesEnergie.ProductionTotale + "W"); // affichage de la prod d'energie en vert

			GUI.color = Color.red;
			Widgets.Label(new Rect(0f, 140f, 300f, 40f), "Consommation : " + statistiquesEnergie.ConsommationTotale + "W"); // affichage de la conso d'energie en rouge
			
			GUI.color = statistiquesEnergie.Bilan >= 0f ? Color.green : Color.red; // affiche le bilan en vert si >= 0, en rouge sinon
			Widgets.Label(new Rect(0f, 155f, 300f, 40f), "Bilan        : " + statistiquesEnergie.Bilan + "W");

			GUI.color = couleurPrecedente; //fin des modifs de couleur

		}
	}
}	