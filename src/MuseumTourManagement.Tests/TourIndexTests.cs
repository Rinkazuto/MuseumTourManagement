using MuseumTourManagement.Core.DataStructures;
using MuseumTourManagement.Core.Models;

namespace MuseumTourManagement.Tests;

[TestClass]
public sealed class TourIndexTests
{
    private TourIndex _index = null!;

    [TestInitialize]
    public void Setup()
    {
        _index = new TourIndex();
        _index.Add("Art", new Tour { TourId = 1 });
        _index.Add("Art", new Tour { TourId = 2 });
        _index.Add("Science", new Tour { TourId = 3 });
    }

    // TI01: Each word only gives back its own tours
    [TestMethod]
    public void GetTours_TwoGroups_OnlyThatGroup()
    {
        Assert.AreEqual(2, _index.GroupCount);
        Assert.AreEqual(2, _index.CountOf("Art"));
        Tour[] science = _index.GetTours("Science");
        Assert.HasCount(1, science);
        Assert.AreEqual(3, science[0].TourId);
    }

    // TI02: A word nobody uses gives an empty array
    [TestMethod]
    public void GetTours_UnknownWord_ReturnsEmptyArray()
    {
        Assert.AreEqual(0, _index.CountOf("Music"));
        Assert.HasCount(0, _index.GetTours("Music"));
    }

    // TI03: Removing the last tour of a group removes the group
    [TestMethod]
    public void Remove_LastTourInGroup_GroupIsGone()
    {
        _index.Remove("Science", 3);
        Assert.AreEqual(1, _index.GroupCount);
        Assert.HasCount(0, _index.GetTours("Science"));
    }

    // TI04: Removing a tour or word that is not there changes nothing
    [TestMethod]
    public void Remove_NotThere_NothingChanges()
    {
        _index.Remove("Music", 1);
        _index.Remove("Art", 99);
        Assert.AreEqual(2, _index.CountOf("Art"));
        Assert.AreEqual(2, _index.GroupCount);
    }

    // TI05: A tour with no word goes in the empty group
    [TestMethod]
    public void Add_NullWord_GoesInEmptyGroup()
    {
        _index.Add(null, new Tour { TourId = 4 });
        Assert.AreEqual(1, _index.CountOf(""));
        _index.Remove(null, 4);
        Assert.AreEqual(0, _index.CountOf(""));
    }
}