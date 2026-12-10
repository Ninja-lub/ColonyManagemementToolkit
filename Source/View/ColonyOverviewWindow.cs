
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

			// Statistiques des pawns
			Widgets.Label(new Rect(40f, 35f, 165f, 40f), "Nombre de colons :");
			Widgets.Label(new Rect(200f, 35f, 100f, 40f), statistiquesColonie.NombreColons.ToString());

			Widgets.Label(new Rect(40f, 55f, 165f, 40f), "Nombre de prisonniers :");
			Widgets.Label(new Rect(200f, 55f, 100f, 40f), statistiquesColonie.NombrePrisonniers.ToString());

			Text.Font = GameFont.Medium;
			Widgets.Label( new Rect(0f, 90f, 300f, 40f), "Bilan energetique de la colonie");

			Text.Font = GameFont.Small;

			Color couleurPrecedente = GUI.color; //couleur de base

			// Statistiques energetiques
			GUI.color = Color.green;
			Widgets.Label(new Rect(40f, 125f, 150f, 40f), "Production :");
			Widgets.Label(new Rect(190f, 125f, 150f, 40f), statistiquesEnergie.ProductionTotale.ToString("F1") + " W"); // affichage de la prod d'energie en vert

			GUI.color = Color.red;
			Widgets.Label(new Rect(40f, 145f, 150f, 40f), "Consommation :");
			Widgets.Label(new Rect(190f, 145f, 150f, 40f), statistiquesEnergie.ConsommationTotale.ToString("F1") + " W"); // affichage de la conso d'energie en rouge
			
			GUI.color = statistiquesEnergie.Bilan >= 0f ? Color.green : Color.red; // affiche le bilan en vert si >= 0, en rouge sinon
			Widgets.Label(new Rect(40f, 165f, 150f, 40f), "Bilan :");
			Widgets.Label(new Rect(190f, 165f, 150f, 40f), statistiquesEnergie.Bilan.ToString("F2") + " W");
			GUI.color = couleurPrecedente; //fin des modifs de couleur

			Widgets.Label(new Rect(40f, 185f, 150f, 40f), "Stockage :");
			Widgets.Label(new Rect(190f, 185f, 200f, 40f), statistiquesEnergie.EnergieStockee.ToString("F2") + " / " + statistiquesEnergie.CapaciteTotale.ToString("F2") + " Wd");

			Widgets.Label(new Rect(40f, 205f, 150f, 40f), "Charge :");
			Widgets.Label(new Rect(190f, 205f, 150f, 40f), statistiquesEnergie.PourcentageCharge.ToString("F1") + " %");

			Widgets.Label(new Rect(40f, 225f, 150f, 40f), "Autonomie :");
			Widgets.Label(new Rect(190f, 225f, 150f, 40f), statistiquesEnergie.AutonomieHeures.ToString("F1") + " heures");
		}
	}
}
