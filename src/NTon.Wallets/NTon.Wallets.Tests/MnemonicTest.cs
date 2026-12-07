namespace NTon.Wallets.Tests;

public class MnemonicTest
{
    [Theory]
    [InlineData(
        "dirt, diary, antique, nature, car, skull, master, assume, ability, identify, escape, settle, party, flash, angle, grit, february, lobster, mask, object, topic, left, decorate, deal",
        "q5lHquhtLcZx8/Q24Y5rgPJXnNjo0MZ7LN5DdRv7bAM="
    )]
    [InlineData(
        "purchase, tray, latin, cruise, feel, input, dinner, clip, eyebrow, silly, artwork, shine, large, goddess, garlic, now, pill, recipe, educate, energy, harvest, stamp, wage, robust",
        "CPP+gLK/xpJMxvFwef4O7ftST6tWXp8V9aTa4Se1/0k="
    )]
    [InlineData(
        "crew, vast, canal, frequent, crime, gallery, enact, goddess, accuse, river, say, spend, sorry, curve, ozone, amateur, method, budget, spot, thank, pass, thumb, miss, actual",
        "dFe9sv6fNyDryY+wyXSH0gBtk3HLs/S+mIxYJ0SGqnM="
    )]
    public void GenerateSeed(string words, string publicKey)
    {
        Mnemonic mnemonic = new(words.Split(", "));

        Assert.Equal(publicKey, Convert.ToBase64String(mnemonic.KeyPair.PublicKey.Span));
    }

    [Fact]
    public void WrongWordsCount()
    {
        Assert.Equal(
            $"Must contain {Mnemonic.WordsCount} {nameof(BIP39)} words. (Parameter 'words')",
            Assert.Throws<ArgumentException>(() => new Mnemonic(["test"])).Message
        );
    }

    [Fact]
    public void WrongWord()
    {
        string[] words = "dirt, diary, antique, nature, car, abcdef, master, assume, ability, identify, escape, settle, party, flash, angle, grit, february, lobster, mask, object, topic, left, decorate, deal".Split(", ");

        Assert.Equal(
            "Invalid mnemonic phrase word 'abcdef'. (Parameter 'words')",
            Assert.Throws<ArgumentException>(() => new Mnemonic(words)).Message
        );
    }
}