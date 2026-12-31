using System;
using System.Collections.Generic;

namespace OpenUtau.Core.Util {
    public class Keymap {
        public int FirstNote = 0;
        public int LastNote = 132;

        // Refers to C4 todo change this
        public int MiddleNote;
        public int BaseNoteKey;
        public double BaseNoteFreq;
        public int[] KeyDegrees;

        public static readonly Keymap DefaultKeymap = new Keymap(
            60, 69, 440.0000d,
            [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11]);

        public Keymap(int middleNote, int baseNoteKey, double baseNoteFreq, int[] keyDegrees) {
            MiddleNote = middleNote;
            BaseNoteKey = baseNoteKey;
            BaseNoteFreq = baseNoteFreq;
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
