using Verse;
using RimWorld;
using System;

namespace ColonyManagementToolkit
{
    public class PowerStatistics
    {
        public float ProductionTotale { get; private set; }
        public float ConsommationTotale { get; private set; }

        public void Update()
        {
            this.ProductionTotale = 0f;
            this.ConsommationTotale = 0f;
            
            if (Find.CurrentMap == null )
            {
                this.ProductionTotale = 0f;
                this.ConsommationTotale = 0f;
                return;
            }

            var batiments = Find.CurrentMap.listerBuildings.allBuildingsColonist;
            foreach ( Building batiment in batiments)
            {
                CompPowerTrader compPower = batiment.TryGetComp<CompPowerTrader>();

                if ( compPower != null )
                {
                    if ( compPower.PowerOutput > 0 )
                    {
                        this.ProductionTotale += compPower.PowerOutput;
                    }
                    else
                    {
                        this.ConsommationTotale += Math.Abs(compPower.PowerOutput);
                    }
                    
                }
            }
        }
    }
}