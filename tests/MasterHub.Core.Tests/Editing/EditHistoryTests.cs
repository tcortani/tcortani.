using MasterHub.Core.Editing;
using Xunit;

namespace MasterHub.Core.Tests.Editing;

public sealed class EditHistoryTests
{
    [Fact]
    public void WholeProfileSnapshot_CanUndoAndRedoAcrossControlFamilies()
    {
        var history = new EditHistory<string>(50);
        const string before = """{"Id":"ship","Keys":[{"Index":0,"Action":"Hotkey","ActionParameter":"F1"}],"Sliders":[{"Index":0,"TargetType":"StarCitizen"}],"Knobs":[{"Index":0,"RotateAction":"None"}],"Dial":{"DisplayWidget":"CommandBridge"},"BaseBrightness":65}""";
        const string after = """{"Id":"ship","Keys":[{"Index":0,"Action":"Hotkey","ActionParameter":"F2"}],"Sliders":[{"Index":0,"TargetType":"StarCitizen","TargetProcessName":"SC"}],"Knobs":[{"Index":0,"RotateAction":"VolumeUp"}],"Dial":{"DisplayWidget":"Clock"},"BaseBrightness":80}""";

        history.Record(before);

        Assert.True(history.TryUndo(after, out var restored));
        Assert.Equal(before, restored);
        Assert.True(history.TryRedo(restored, out var redone));
        Assert.Equal(after, redone);
    }

    [Fact]
    public void RecordingNewProfileSnapshot_ClearsRedoBranch()
    {
        var history = new EditHistory<string>();
        history.Record("profile-before");
        Assert.True(history.TryUndo("profile-after", out _));

        history.Record("new-edit-before");

        Assert.False(history.CanRedo);
        Assert.True(history.CanUndo);
    }
}
