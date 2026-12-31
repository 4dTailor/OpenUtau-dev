using System;

namespace OpenUtau.Core.Util {
    public class Scale {
        public Interval[] PitchLine;
        public int PitchCount => PitchLine.Length;
        public double PitchOctave => PitchLine[^1].Cents;

        // Test Note scale
        public static readonly Scale DefaultScale = new Scale(
            new Interval[] {
                new(100.0000f),
                new(200.0000f),
                new(300.0000f),
                new(400.0000f),
                new(500.0000f),
                new(600.0000f),
                new(700.0000f),
                new(800.0000f),
                new(900.0000f),
                new(1000.0000f),
                new(1100.0000f),
                new(2,1),
            });

        public static readonly Scale SevenToneJICm = new Scale(
            new Interval[] {
                new(9,8),
                new(5,4),
                new(4,3),
                new(3,2),
                new(5,3),
                new(15,8),
                new(2,1),
            }); 
        
        public static readonly Scale TwelveToneJICm = new Scale(
            new Interval[] {
                new(256,243),
                new(9,8),
                new(32,27),
                new(81,64),
                new(4,3),
                new(729,512),
                new(3,2),
                new(128,81),
                new(27,16),
                new(16,9),
                new(243,128),
                new(2,1),
            }); 
        
    
        public Scale(Interval[] pitchLine) {
            this.PitchLine = pitchLine;
        
            // TODO, add implied 0.0 cent pitch
        }

        public Interval GetInterval(int key) {
            return PitchLine[key % PitchCount];
        }
    }

    public class Interval {
        public double Cents;
        
        public Interval(UInt32 numerator, UInt32 denominator) {
            if (denominator == 0) denominator = 1;
            Cents = 1200 * Math.Log2((double)numerator / denominator);
        }

        public Interval(float cents) {
            Cents = cents;
        }

        public double GetRatio() {
            return Math.Pow(2, Cents / 1200d);
        }

        public double GetRatio(double offset) {
            return Math.Pow(2, (Cents + offset) / 1200d);
        }
    }
}
