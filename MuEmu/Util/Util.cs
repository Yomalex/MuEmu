using System;
using System.Collections.Generic;
using System.Text;

namespace MuEmu.Util
{
    static internal class Util
    {
        static public ushort flatStat(double stat)
        {
            long statInt = (long)stat;

            var scaler = 2.0;
            var power = Math.Floor(Math.Log10(stat)/ scaler);
            double statFraction = stat / Math.Pow(10, power * scaler);
            return (ushort)(power * 1000 + statFraction*10);

            /*double statFraction = statInt % short.MaxValue;
            statFraction /= short.MaxValue;
            statFraction *= 1000;
            var counter = (ushort)(stat / short.MaxValue);

            return (ushort)(counter * 1000 + Math.Ceiling(statFraction));*/
        }
    }
}
