using System;
using System.Collections.Generic;

namespace OpenUtau.Core.Util {
    public class Keymap {
        public int FirstNote = 0;
        public int LastNote = 132;

        // Refers to C4 todo change this
        public int MiddleNote;          // Start of scale
        public int BaseKey;             // "A4" reference note
        public double BaseFreq;         // 440Hz reference note
        public int[] KeyDegrees;

        public static readonly Keymap DefaultKeymap = new Keymap(
            60, 69, 440.0000d,
            []);

        public Keymap(int middleNote, int baseKey, double baseFreq, int[] keyDegrees) {
            MiddleNote = middleNote;
            BaseKey = baseKey;
            BaseFreq = baseFreq;
            KeyDegrees = keyDegrees;
        }

        public int GetDegree(int tone) {
            if (tone < FirstNote || tone > LastNote) return -1;
            if (KeyDegrees.Length == 0) return tone;

            int keyRem = tone % KeyDegrees.Length;
            int keyMod = keyRem >= 0 ? keyRem : keyRem + KeyDegrees.Length;
            return KeyDegrees[keyMod];
        }

        public int GetOctave(int tone) {
            if (KeyDegrees.Length == 0 || GetDegree(tone) == -1) return 0;
            
            int offset = tone - MiddleNote;
            if (offset >= 0) {
                return offset / KeyDegrees.Length;
            } else {
                return (offset + 1) / KeyDegrees.Length - 1;
            }
        }
    }
}
