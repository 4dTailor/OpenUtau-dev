using System;
using System.Collections.Generic;

namespace OpenUtau.App.MusicTheory;

public class Keymap {
    public int?[] KeyDegrees;

    public static readonly Keymap DefaultKeymap = new Keymap([
        0,
        1,
        2,
        3,
        4,
        5,
        6,
        7,
        8,
        9,
        10,
        11,
    ]);


    public Keymap(int?[] keyDegrees) {
        KeyDegrees = keyDegrees;
    }
}
