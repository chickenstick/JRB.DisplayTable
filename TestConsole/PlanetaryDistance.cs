using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using JRB.ConsoleUtilities;

namespace TestConsole
{
    internal class PlanetaryDistance : IColorCodedItem
    {

        public PlanetaryDistance(Planet personA, Planet personB, DistanceEnum distanceBetween)
        {
            this.PlanetA = personA;
            this.PlanetB = personB;
            this.DistanceBetween = distanceBetween;
        }

        public Planet PlanetA { get; set; }
        public Planet PlanetB { get; set; }
        public DistanceEnum DistanceBetween { get; set; }

        public ConsoleColor OutputColor
        {
            get
            {
                switch (DistanceBetween)
                {
                    case DistanceEnum.FarAway:
                        return ConsoleColor.Cyan;
                    case DistanceEnum.Medium:
                        return ConsoleColor.Yellow;
                    case DistanceEnum.Close:
                        return ConsoleColor.Magenta;
                    case DistanceEnum.Orbiting:
                        return ConsoleColor.Red;
                    default:
                        throw new InvalidOperationException($"The property '{nameof(DistanceBetween)}' was not set to a known value.");
                }
            }
        }

        public string GetInitialDisplayText() => DistanceBetween.ToString();

        public string GetSubsequentDisplayText() => GetInitialDisplayText();

    }
}
