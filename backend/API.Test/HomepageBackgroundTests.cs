using API.Controllers;
using NUnit.Framework;

namespace API.Test;

public class HomepageBackgroundTests
{
    [Test]
    public void ItUsesTheMenuImageWhenUnset()
    {
        Assert.That(HomepageBackground.Resolve(null), Is.EqualTo(HomepageBackground.DefaultUrl));
        Assert.That(HomepageBackground.Resolve("  "), Is.EqualTo(HomepageBackground.DefaultUrl));
    }

    [Test]
    public void ItKeepsAHttpsImageAddress()
    {
        const string christmas = "https://media.hitmaps.com/img/hitman3/backgrounds/christmas.jpg";

        Assert.That(HomepageBackground.Resolve("  " + christmas + "  "), Is.EqualTo(christmas));
    }

    [Test]
    public void ItRejectsAddressesThatCouldBreakThePageStyle()
    {
        Assert.That(HomepageBackground.Resolve("http://media.hitmaps.com/img/bg.jpg"), Is.EqualTo(HomepageBackground.DefaultUrl));
        Assert.That(HomepageBackground.Resolve("https://user:pass@media.hitmaps.com/img/bg.jpg"), Is.EqualTo(HomepageBackground.DefaultUrl));
        Assert.That(HomepageBackground.Resolve("https://media.hitmaps.com/img/bg.jpg');background:url('https://evil.example/x"), Is.EqualTo(HomepageBackground.DefaultUrl));
        Assert.That(HomepageBackground.Resolve("not a url"), Is.EqualTo(HomepageBackground.DefaultUrl));
    }
}
