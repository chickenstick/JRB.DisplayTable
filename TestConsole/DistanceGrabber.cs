using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestConsole
{
    internal class DistanceGrabber
    {

        private int _currentIndex;
        private static readonly DistanceEnum[] POSSIBLE_VALUES = Enum.GetValues<DistanceEnum>();

        public DistanceGrabber()
        {
            _currentIndex = 0;
        }

        public DistanceEnum GetNext()
        {
            DistanceEnum result = POSSIBLE_VALUES[_currentIndex];
            _currentIndex += 1;
            if (_currentIndex >= POSSIBLE_VALUES.Length)
            {
                _currentIndex = 0;
            }
            return result;
        }

    }
}
