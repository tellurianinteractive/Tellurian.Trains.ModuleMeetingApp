namespace Tellurian.Trains.MeetingApp.Client.Tests;

[TestClass]
public sealed class ToastServiceTests
{
    [TestMethod]
    public void ToastIsShownForTwoSeconds()
    {
        var time = new FakeTimeProvider();
        var target = new ToastService(time);

        target.ShowSuccess("Saved");
        Assert.HasCount(1, target.Toasts);
        Assert.AreEqual(ToastLevel.Success, target.Toasts[0].Level);

        time.Advance(TimeSpan.FromSeconds(1.9));
        Assert.HasCount(1, target.Toasts);
        time.Advance(TimeSpan.FromSeconds(0.2));
        Assert.IsEmpty(target.Toasts);
    }

    [TestMethod]
    public void ClearRemovesAllToastsAndNotifies()
    {
        var target = new ToastService(new FakeTimeProvider());
        var changes = 0;
        target.Changed += (sender, e) => changes++;
        target.ShowInfo("One");
        target.ShowError("Two");

        target.Clear();

        Assert.IsEmpty(target.Toasts);
        Assert.AreEqual(3, changes);
    }
}
