namespace BetrayalAtKrondor.Tests.Location;

using GameData.Resources.Location;
using Xunit;

/// <summary>
/// The full map names the town under the pointer — <c>fmap_getTownIconAtMouse</c> and the label
/// placement in <c>UI_full_map</c>, TASK-793.
/// </summary>
public class FullMapTownHoverTests {
    // The shipped header (3,3,9,9) scaled into canonical space (x5 / x6).
    private static FullMapTowns Towns() => new("FMAP_TWN.DAT") {
        IconAnchorX = 15, IconAnchorY = 18, IconWidth = 45, IconHeight = 54,
        Towns = {
            new FullMapTown { Name = "Krondor", X = 400, Y = 600 },
            new FullMapTown { Name = "Sethanon", X = 1000, Y = 300 },
        },
    };

    [Fact]
    public void ThePointerOverATownsIconFindsIt() {
        // x0 = X - (W - anchor)/2 = 385, inclusive to x0 + W = 430; y0 = 600 - 18 = 582 .. 636.
        Assert.Equal(0, Towns().TownAt(400, 600));
        Assert.Equal(0, Towns().TownAt(385, 582));
        Assert.Equal(0, Towns().TownAt(430, 636));
        Assert.Equal(1, Towns().TownAt(1010, 310));
    }

    [Fact]
    public void JustOutsideTheIconFindsNothing() {
        Assert.Equal(-1, Towns().TownAt(384, 600));
        Assert.Equal(-1, Towns().TownAt(431, 600));
        Assert.Equal(-1, Towns().TownAt(400, 581));
        Assert.Equal(-1, Towns().TownAt(400, 637));
    }

    [Fact]
    public void AFingerNearATownFindsIt_FarFromAnyFindsNothing() {
        Assert.Equal(0, Towns().TownNear(400, 660));
        Assert.Equal(1, Towns().TownNear(1060, 290));
        Assert.Equal(-1, Towns().TownNear(700, 450));
    }

    [Fact]
    public void BetweenTwoTownsAFingerFindsTheNearer() {
        FullMapTowns towns = Towns();
        towns.Towns.Add(new FullMapTown { Name = "Sarth", X = 450, Y = 600 });
        Assert.Equal(0, towns.TownNear(420, 600));
        Assert.Equal(2, towns.TownNear(445, 600));
    }

    [Fact]
    public void TheLabelIsCentredOverTheTownOneLabelHeightAbove() {
        (int centreX, int top) = Towns().LabelPlacement(0, labelHeight: 66);
        Assert.Equal(400 + 15 / 2, centreX);
        Assert.Equal(600 - 66, top);
    }

    [Fact]
    public void ThePartysMarkerOnATownsIconNamesIt_ElsewhereNothing() {
        // Markers are percent of the 1600x1200 frame: (400, 600) is 25% / 50%.
        Assert.Equal("Krondor", Towns().NameUnder(new GameData.Resources.Data.FullMapIcon(true, 25f, 50f, 2)));
        Assert.Null(Towns().NameUnder(new GameData.Resources.Data.FullMapIcon(true, 50f, 75f, 2)));
        Assert.Null(Towns().NameUnder(new GameData.Resources.Data.FullMapIcon(false, 25f, 50f, 2)));
    }
}
