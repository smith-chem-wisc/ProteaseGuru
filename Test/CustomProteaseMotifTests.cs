using NUnit.Framework;
using Omics.Digestion;
using ProteaseGuru.Engine;
using Proteomics.ProteolyticDigestion;

namespace ProteaseGuru.Test;

[TestFixture]
public class CustomProteaseMotifTests
{
    [TestCase("C", new[] { "K" }, new string[0], "K|")]
    [TestCase("C", new[] { "K" }, new[] { "P" }, "K[P]|")]
    [TestCase("C", new[] { "K", "R" }, new[] { "P", "E" }, "K[P]|,K[E]|,R[P]|,R[E]|")]
    [TestCase("N", new[] { "D", "E" }, new string[0], "|D,|E")]
    [TestCase("N", new[] { "D" }, new[] { "P", "E" }, "|D[P],|D[E]")]
    [TestCase(null, new[] { "K" }, new[] { "P" }, "")]
    public void BuildMotifString_WritesOneMotifPerSiteAndBlocker(string? terminus, string[] sites, string[] blockers, string expected)
    {
        Assert.That(MzLibExtensions.BuildMotifString(sites, blockers, terminus), Is.EqualTo(expected));
    }

    [Test]
    public void BuildMotifString_EveryBlockerPreventsCleavage()
    {
        string motif = MzLibExtensions.BuildMotifString(new[] { "K" }, new[] { "P", "E" }, "C");
        var protease = new Protease("two blockers", CleavageSpecificity.Full, null, null, DigestionMotif.ParseDigestionMotifsFromString(motif));

        // Its K are followed by P, E and A: only the last is cut (the protein's ends are listed too)
        Assert.That(protease.GetDigestionSiteIndices("AKPAKEAKA"), Is.EqualTo(new[] { 0, 8, 9 }));
    }
}
