using Verse;

namespace ColonyManagementToolkit
{
    public class ColonyStatistics
    {
        public int NombreColons { get; private set; }
        public int NombrePrisonniers { get; private set; }

        public void Update()
        {
            
            if (Find.CurrentMap == null )
            {
                this.NombreColons = 0;
                this.NombrePrisonniers = 0;
                return;
            }

            this.NombreColons = Find.CurrentMap.mapPawns.FreeColonists.Count;
            this.NombrePrisonniers = Find.CurrentMap.mapPawns.PrisonersOfColony.Count;
        }
    }
}