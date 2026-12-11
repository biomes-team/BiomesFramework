using UnityEngine;
using Verse;
using Verse.Noise;

namespace BiomesCore.ThingComponents
{
	public class CompProperties_CompTerrainRecolor : CompProperties
	{
		public CompProperties_CompTerrainRecolor() => compClass = typeof(CompTerrainRecolor);
	}

	public class CompTerrainRecolor : ThingComp
	{

		private Color? color;

		private CompProperties_CompTerrainRecolor Props => (CompProperties_CompTerrainRecolor) props;

		public CompTerrainRecolor()
		{
		}

		public override void PostSpawnSetup(bool respawningAfterLoad)
		{
			base.PostSpawnSetup(respawningAfterLoad);
			try
			{
				var colorable = parent.GetComp<CompColorable>();
				if (color == null)
				{
					color = parent.Position.GetTerrain(parent.Map).color;
					if (color.HasValue)
					{
						colorable?.SetColor(color.Value);
					}
					else
					{
						color = Find.World.NaturalRockTypesIn(parent.Map.Tile).RandomElement().graphicData.color;
						colorable?.SetColor(color.Value);
					}
				}
				else
				{
					colorable?.SetColor(color.Value);
				}
			}
			catch
			{
				Log.Warning("Failed find color for terrain.");
			}
		}

		public override void PostExposeData()
		{
			base.PostExposeData();
			Scribe_Values.Look(ref color, "color");
		}

	}
}