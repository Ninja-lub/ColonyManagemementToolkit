using Verse;
using RimWorld;
using System;

namespace ColonyManagementToolkit
{
    public class PowerStatistics
    {
        public float ProductionTotale { get; private set; } // defini si on petu acceder/modifier les variables 
        public float ConsommationTotale { get; private set; }
        public float Bilan => this.ProductionTotale - this.ConsommationTotale; // se recalcule tout seul a chaque acces dessus
        public void Update()
        {
            this.ProductionTotale = 0f;
            this.ConsommationTotale = 0f;
            
            if (Find.CurrentMap == null ) { return; }

            var batiments = Find.CurrentMap.listerBuildings.allBuildingsColonist; // var definie le type a la compilation
            foreach ( Building batiment in batiments) // ensemble des batiments de la map
            {
                CompPowerTrader compPower = batiment.TryGetComp<CompPowerTrader>(); // prend l'output d'energei ( negatif ou positif)

                if ( compPower != null ) // si null alors batiment ne consomme ou ne produit pas
                {   
                    if ( compPower.PowerOutput > 0 )
                    {
                        this.ProductionTotale += compPower.PowerOutput;
                    }
                    else
                    {
                        this.ConsommationTotale += Math.Abs(compPower.PowerOutput); // on ajoute la valeur absolue d'output car negatif si consommateur
                    }
                    
                }
            }
        }
    }
}