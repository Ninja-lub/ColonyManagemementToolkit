using Verse;
using RimWorld;
using System;

namespace ColonyManagementToolkit
{
    public class PowerStatistics
    {
        public float ProductionTotale { get; private set; } // defini si on petu acceder/modifier les variables 
        public float ConsommationTotale { get; private set; }
        public float EnergieStockee { get; private set; }
        public float CapaciteTotale { get; private set; }
        public float Bilan => this.ProductionTotale - this.ConsommationTotale; // se recalcule tout seul a chaque acces dessus
        public float PourcentageCharge => this.CapaciteTotale > 0f ? (this.EnergieStockee/this.CapaciteTotale) * 100f : 0f; // batteries chargées a un certain %
        public float AutonomieHeures => this.Bilan < 0f ? (this.EnergieStockee / -this.Bilan ) *24f : float.PositiveInfinity;
        public void Update()
        {
            this.ProductionTotale = 0f;
            this.ConsommationTotale = 0f;
            this.EnergieStockee = 0f;
            this.CapaciteTotale = 0f;
            
            if (Find.CurrentMap == null ) { return; }
            if (Find.CurrentMap.powerNetManager == null ) { return; }

            var reseaux = Find.CurrentMap.powerNetManager.AllNetsListForReading; // var definie le type a la compilation
            foreach ( PowerNet reseau in reseaux) // ensemble des batiments de la map
            {
                foreach (CompPowerTrader compPower in reseau.powerComps)
                {
                    if (compPower.parent.Faction == Faction.OfPlayer)
                    {
                        if (compPower.PowerOutput > 0f)
                        {
                            this.ProductionTotale += compPower.PowerOutput;
                        }
                        else
                        {
                            this.ConsommationTotale += Math.Abs(compPower.PowerOutput);
                        }
                    }
                }
                
                foreach( CompPowerBattery batterie in reseau.batteryComps)
                {
                    if (batterie.parent.Faction == Faction.OfPlayer)
                    {
                        this.EnergieStockee += batterie.StoredEnergy;
                        this.CapaciteTotale += batterie.Props.storedEnergyMax;
                    }
                }
            } 
        }
    }
}