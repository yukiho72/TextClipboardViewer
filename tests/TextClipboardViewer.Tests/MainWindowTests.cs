using System.Collections.Generic;
using TextClipboardViewer;
using Xunit;

namespace TextClipboardViewer.Tests;

public class MainWindowTests
{
    private const int WsExTopmost = 0x00000008;
    private const int WsExTransparent = 0x00000020;

    // 物理pxのモニタ作業領域(例): 主=原点から2048x1032、第2モニタは左側(負座標)
    private static readonly MainWindow.PixelRect Primary = new(0, 0, 2048, 1032);
    private static readonly MainWindow.PixelRect Display2 = new(-1920, 0, 1920, 1032);
    private static readonly IReadOnlyList<MainWindow.PixelRect> TwoScreens = new[] { Primary, Display2 };

    [Fact]
    public void 主モニタ内に収まる位置はそのまま使う()
    {
        var saved = new MainWindow.PixelRect(100, 100, 320, 180);
        Assert.Equal(saved, MainWindow.EnsureVisibleBounds(saved, TwoScreens, Primary));
    }

    [Fact]
    public void 第2モニタ内に収まる負座標の位置はそのまま使う()
    {
        // 第2モニターがつながっている限り同じ位置に出す、が主目的
        var saved = new MainWindow.PixelRect(-642, 100, 461, 339);
        Assert.Equal(saved, MainWindow.EnsureVisibleBounds(saved, TwoScreens, Primary));
    }

    [Fact]
    public void どのモニタとも交差しない位置は主モニタへ戻す()
    {
        var saved = new MainWindow.PixelRect(5000, 5000, 320, 180);
        var result = MainWindow.EnsureVisibleBounds(saved, TwoScreens, Primary);
        Assert.Equal(new MainWindow.PixelRect(100, 100, 320, 180), result);
    }

    [Fact]
    public void 可視部分が半分未満なら主モニタへ戻す()
    {
        // 実際に表示されなくなっていたケース: 第2モニタの最下部で大半が画面外
        var saved = new MainWindow.PixelRect(-954, 1000, 347, 120);
        var result = MainWindow.EnsureVisibleBounds(saved, TwoScreens, Primary);
        Assert.Equal(new MainWindow.PixelRect(100, 100, 347, 120), result);
    }

    [Fact]
    public void 主モニタより大きいサイズは作業領域に収める()
    {
        var saved = new MainWindow.PixelRect(10, 10, 5000, 5000);
        var result = MainWindow.EnsureVisibleBounds(saved, TwoScreens, Primary);
        Assert.Equal(new MainWindow.PixelRect(0, 0, 2048, 1032), result);
    }

    [Fact]
    public void OSのTOPMOSTフラグが健在なら再アサートしない()
    {
        Assert.False(TextClipboardViewer.MainWindow.ShouldReassertTopmost(WsExTopmost));
        // 他の拡張スタイルが立っていてもTOPMOSTがあれば復帰不要
        Assert.False(TextClipboardViewer.MainWindow.ShouldReassertTopmost(WsExTopmost | WsExTransparent));
    }

    [Fact]
    public void OSのTOPMOSTフラグが失われていたら再アサートする()
    {
        Assert.True(TextClipboardViewer.MainWindow.ShouldReassertTopmost(0));
        Assert.True(TextClipboardViewer.MainWindow.ShouldReassertTopmost(WsExTransparent));
    }
}
