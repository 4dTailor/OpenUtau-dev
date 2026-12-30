using ReactiveUI;

namespace OpenUtau.App.MusicTheory;

public class Scale {
    public string[] pitchLine;

    // Note scale
    public static readonly Scale DefaultScale = new Scale( [
        "100.0000",
        "200.0000",
        "300.0000",
        "400.0000",
        "500.0000",
        "600.0000",
        "700.0000",
        "800.0000",
        "900.0000",
        "1000.0000",
        "1100.0000",
        "2/1",
    ]);
    
    public Scale(string[] pitchLine) {
        this.pitchLine = pitchLine;
        
        // TODO, add implied 0.0 cent pitch
    }
}
