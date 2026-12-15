using MuseumTourManagement.Core.DataStructures;

namespace MuseumTourManagement.Tests;

[TestClass]
public sealed class SimpleHashTableTests
{
    private SimpleHashTable<int, string> _table = null!;

    [TestInitialize]
    public void Setup()
    {
        _table = new SimpleHashTable<int, string>();
    }

    // HT01: A new table has no tours
    [TestMethod]
    public void Constructor_NewTable_CountIsZero()
    {
        Assert.AreEqual(0, _table.Count);
    }

    // HT02: Capacity 0 must be refused (finding R1)
    [TestMethod]
    public void Constructor_CapacityZero_ThrowsArgumentOutOfRangeException()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new SimpleHashTable<int, string>(0));
    }
    
    // HT03: Adding one tour sets Count to 1
    [TestMethod]
    public void Put_NewKey_CountIsOneAndGetReturnsValue()
    {
        _table.Put(6, "Leonardo Highlights");
        Assert.AreEqual(1, _table.Count);
        Assert.AreEqual("Leonardo Highlights", _table.Get(6));
    }
    
    // HT04: 1000 tours are all found with the right title
    [TestMethod]
    public void Put_OneThousandKeys_CountAndAllFound()
    {
        for (int i = 1; i <= 1000; i++)
        {
            _table.Put(i, "Tour" + i);
        }

        Assert.AreEqual(1000, _table.Count);

        for (int i = 1; i <= 1000; i++)
        {
            Assert.IsTrue(_table.ContainsKey(i));
            Assert.AreEqual("Tour" + i, _table.Get(i));
        }

        Assert.AreEqual(2048, _table.Capacity);
    }

    // HT05: Adding an existing ID replaces its title
    [TestMethod]
    public void Put_SameKeyTwice_UpdatesValueAndKeepsCount()
    {
        _table.Put(1, "Old");
        _table.Put(1, "New");

        Assert.AreEqual(1, _table.Count);
        Assert.AreEqual("New", _table.Get(1));
    }
    
    // HT07: Get returns the right title for each of three tours
    [TestMethod]
    public void Get_ThreeKeys_ReturnsEachMatchingValue()
    {
        _table.Put(2, "Inside the Inventor's Workshop");
        _table.Put(4, "Le corps humain");
        _table.Put(6, "Leonardo Highlights");
        Assert.AreEqual("Inside the Inventor's Workshop", _table.Get(2));
        Assert.AreEqual("Le corps humain", _table.Get(4));
        Assert.AreEqual("Leonardo Highlights", _table.Get(6));
    }
    
    // HT08: An unknown ID throws an error
    [TestMethod]
    public void Get_MissingKey_ThrowsKeyNotFoundException()
    {
        _table.Put(6, "Leonardo Highlights");

        Assert.ThrowsExactly<KeyNotFoundException>(() => _table.Get(99));
    }

    // HT09: An empty table throws an error on Get
    [TestMethod]
    public void Get_EmptyTable_ThrowsKeyNotFoundException()
    {
        Assert.ThrowsExactly<KeyNotFoundException>(() => _table.Get(1));
    }

    // HT10: ContainsKey says whether an ID is stored
    [TestMethod]
    public void ContainsKey_ExistingAndMissingKey_ReturnsTrueThenFalse()
    {
        _table.Put(7, "Faith and Light");
        Assert.IsTrue(_table.ContainsKey(7));
        Assert.IsFalse(_table.ContainsKey(50));
    }

    // HT11: Removing one tour keeps the other
    [TestMethod]
    public void Remove_ExistingKey_ReturnsTrueAndCountDropsByOne()
    {
        _table.Put(6, "Leonardo Highlights");
        _table.Put(4, "Le corps humain");
        bool removed = _table.Remove(6);
        Assert.IsTrue(removed);
        Assert.IsTrue(_table.ContainsKey(4));
        Assert.AreEqual(1, _table.Count);
        Assert.IsFalse(_table.ContainsKey(6));
    }

    // HT12: Removing an unknown ID changes nothing
    [TestMethod]
    public void Remove_MissingKey_ReturnsFalseAndCountUnchanged()
    {
        _table.Put(2, "Inside the Inventor's Workshop");
        bool removed = _table.Remove(30);
        Assert.IsFalse(removed);
        Assert.AreEqual(1, _table.Count);
    }

    // HT13: Removing the last tour empties the table
    [TestMethod]
    public void Remove_OnlyItem_TableIsEmpty()
    {
        _table.Put(5, "Notebooks of Nature");
        _table.Remove(5);
        Assert.AreEqual(0, _table.Count);
        Assert.ThrowsExactly<KeyNotFoundException>(() => _table.Get(5));
    }

    // HT14: A removed ID can be used again
    [TestMethod]
    public void Remove_ThenPutSameKey_FoundAgain()
    {
        _table.Put(3, "L'occhio del pittore");
        _table.Remove(3);
        _table.Put(3, "The Painter's Eye");
        Assert.AreEqual("The Painter's Eye", _table.Get(3));
        Assert.AreEqual(1, _table.Count);
    }

    // HT15: IDs 16 apart land in the same bucket
    [TestMethod]
    public void Put_KeysInSameBucket_AllFound()
    {
        _table.Put(2, "The Last Supper");
        _table.Put(18, "Bones, Muscles and Tendons of the Hand");
        _table.Put(34, "La Belle Ferronniere");
        Assert.AreEqual("The Last Supper", _table.Get(2));
        Assert.AreEqual("Bones, Muscles and Tendons of the Hand", _table.Get(18));
        Assert.AreEqual("La Belle Ferronniere", _table.Get(34));
        Assert.AreEqual(3, _table.Count);
    }

    // HT16: Removing the middle tour keeps the chain linked
    [TestMethod]
    public void Remove_MiddleOfChain_OthersStillFound()
    {
        _table.Put(2, "The Last Supper");
        _table.Put(18, "Bones, Muscles and Tendons of the Hand");
        _table.Put(34, "La Belle Ferronniere");
        _table.Remove(18);
        Assert.IsFalse(_table.ContainsKey(18));
        Assert.AreEqual("The Last Supper", _table.Get(2));
        Assert.AreEqual("La Belle Ferronniere", _table.Get(34));
        Assert.AreEqual(2, _table.Count);
    }

    // HT17: The 13th tour fills over 75%, so capacity doubles
    [TestMethod]
    public void Put_ThirteenthItem_CapacityDoublesTo32()
    {
        for (int i = 1; i <= 12; i++)
        {
            _table.Put(i, "Tour" + i);
        }

        Assert.AreEqual(16, _table.Capacity);
        _table.Put(13, "13th Tour");
        Assert.AreEqual(32, _table.Capacity);
    }

    // HT18: No tour is lost or changed when the table resizes
    [TestMethod]
    public void Resize_AfterThirteenItems_AllStillFound()
    {
        for (int i = 1; i <= 13; i++)
        {
            _table.Put(i, "Tour" + i);
        }

        Assert.AreEqual(13, _table.Count);

        for (int i = 1; i <= 13; i++)
        {
            Assert.IsTrue(_table.ContainsKey(i));
            Assert.AreEqual("Tour" + i, _table.Get(i));
        }
    }
    
    // HT19: GetAllValues returns every tour once
    [TestMethod]
    public void GetAllValues_ThreeTours_EachReturnedOnce()
    {
        _table.Put(2, "Inside the Inventor's Workshop");
        _table.Put(4, "Le corps humain");
        _table.Put(6, "Leonardo Highlights");
        string[] all = _table.GetAllValues();
        Assert.HasCount(3, all);
        CollectionAssert.Contains(all, "Inside the Inventor's Workshop");
        CollectionAssert.Contains(all, "Le corps humain");
        CollectionAssert.Contains(all, "Leonardo Highlights");
        CollectionAssert.AllItemsAreUnique(all);
    }
    
    // HT20: An empty table returns an empty array
    [TestMethod]
    public void GetAllValues_EmptyTable_ReturnsEmptyArray()
    {
        string[] all = _table.GetAllValues();
        Assert.HasCount(0, all);
    }
    
    // HT22: 100,000 tours are all found with the right title
    [TestMethod]
    public void Put_OneHundredThousandKeys_AllFound()
    {
        for (int i = 1; i <= 100000; i++)
        {
            _table.Put(i, "Tour" + i);
        }

        Assert.AreEqual(100000, _table.Count);

        for (int i = 1; i <= 100000; i++)
        {
            Assert.IsTrue(_table.ContainsKey(i));
            Assert.AreEqual("Tour" + i, _table.Get(i));
        }

        Assert.AreEqual(262144, _table.Capacity);
    }
    
    // HT23: A capacity 1 table stores a tour and grows to 2
    [TestMethod]
    public void Constructor_CapacityOne_StoresTourAndResizesToTwo()
    {
        var small = new SimpleHashTable<int, string>(1);
        small.Put(3, "L'occhio del pittore");
        Assert.AreEqual("L'occhio del pittore", small.Get(3));
        Assert.AreEqual(2, small.Capacity);
    }
    
    // HT24: A negative capacity is refused
    [TestMethod]
    public void Constructor_NegativeCapacity_ThrowsArgumentOutOfRangeException()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new SimpleHashTable<int, string>(-1));
    }
    
    // HT25: -5 and 5 share a bucket and keep their own titles
    [TestMethod]
    public void PutAndGet_NegativeAndPositiveSameBucket_BothFound()
    {
        _table.Put(-5, "Leonardo Highlights");
        _table.Put(5, "Le corps humain");
        Assert.AreEqual("Leonardo Highlights", _table.Get(-5));
        Assert.AreEqual("Le corps humain", _table.Get(5));
        Assert.AreEqual(2, _table.Count);
    }
    
    // HT26: Removing both ends of a chain keeps the middle
    [TestMethod]
    public void Remove_FirstAndLastOfChain_MiddleStillFound()
    {
        _table.Put(2, "The Last Supper");
        _table.Put(18, "Bones, Muscles and Tendons of the Hand");
        _table.Put(34, "La Belle Ferronniere");
        _table.Remove(34);
        _table.Remove(2);
        Assert.IsTrue(_table.ContainsKey(18));
        Assert.AreEqual("Bones, Muscles and Tendons of the Hand", _table.Get(18));
        Assert.IsFalse(_table.ContainsKey(2));
        Assert.IsFalse(_table.ContainsKey(34));
        Assert.AreEqual(1, _table.Count);
    }
    
    // HT27: Removing from an empty table changes nothing
    [TestMethod]
    public void Remove_EmptyTable_ReturnsFalse()
    {
        bool removed = _table.Remove(30);
        Assert.IsFalse(removed);
        Assert.AreEqual(0, _table.Count);
    }
        
    // HT28: GetAllValues still returns every tour after a resize
    [TestMethod]
    public void GetAllValues_AfterResize_ReturnsEveryTourOnce()
    {
        for (int i = 1; i <= 13; i++)
        {
            _table.Put(i, "Tour" + i);
        }
        string[] all = _table.GetAllValues();
        Assert.HasCount(13, all);
        CollectionAssert.AllItemsAreUnique(all);
        for (int i = 1; i <= 13; i++)
        {
            CollectionAssert.Contains(all, "Tour" + i);
        }
    }

    //HT29: 12 tours in 16 buckets is the limit of 0.75, the 13th doubles the table
    [TestMethod]
    public void LoadFactor_ThirteenthTour_DropsAfterResize()
    {
        for (int i = 1; i <= 12; i++)
        {
            _table.Put(i, "Tour" + i);
        }
        Assert.AreEqual(0.75, _table.LoadFactor);
        _table.Put(13, "Tour13");
        Assert.AreEqual(13.0 / 32, _table.LoadFactor);
    }

    // HT30: IDs given out 1, 2, 3 by the database never share a bucket
    [TestMethod]
    public void LongestChain_TenThousandIdsInOrder_IsOne()
    {
        for (int i = 1; i <= 10000; i++)
        {
            _table.Put(i, "Tour" + i);
        }
        Assert.AreEqual(1, _table.LongestChain());
    }

    // HT31: IDs that all land in bucket 0 make one long chain (worst case)
    [TestMethod]
    public void LongestChain_AllInOneBucket_IsEveryTour()
    {
        for (int i = 1; i <= 10; i++)
        {
            _table.Put(i * 1024, "Tour" + i);
        }
        Assert.AreEqual(10, _table.LongestChain());
    }

    // HT32: 8 of 32 is exactly 25% so it stays, 7 is under so it halves to 16
    [TestMethod]
    public void Remove_UnderQuarterFull_CapacityHalves()
    {
        for (int i = 1; i <= 13; i++)
        {
            _table.Put(i, "Tour" + i);
        }
        for (int i = 13; i > 8; i--)
        {
            _table.Remove(i);
        }
        Assert.AreEqual(32, _table.Capacity);
        _table.Remove(8);
        Assert.AreEqual(16, _table.Capacity);
        Assert.AreEqual(7, _table.Count);
        for (int i = 1; i <= 7; i++)
        {
            Assert.AreEqual("Tour" + i, _table.Get(i));
        }
    }

    // HT33: Removing everything never shrinks below the starting 16
    [TestMethod]
    public void Remove_EveryTour_CapacityBackToStart()
    {
        for (int i = 1; i <= 1000; i++)
        {
            _table.Put(i, "Tour" + i);
        }
        for (int i = 1; i <= 1000; i++)
        {
            Assert.IsTrue(_table.Remove(i));
        }
        Assert.AreEqual(0, _table.Count);
        Assert.AreEqual(16, _table.Capacity);
    }

    // HT34: Text keys with the same letters in another order keep their own values
    [TestMethod]
    public void PutAndGet_TextKeys_EachFound()
    {
        var words = new SimpleHashTable<string, int>();
        words.Put("Art", 1);
        words.Put("Rat", 2);
        words.Put("Tar", 3);
        words.Put("", 4);
        Assert.AreEqual(1, words.Get("Art"));
        Assert.AreEqual(2, words.Get("Rat"));
        Assert.AreEqual(3, words.Get("Tar"));
        Assert.AreEqual(4, words.Get(""));
        Assert.IsFalse(words.ContainsKey("art"));
    }

    // HT35: Long text goes past the int limit and is still found
    [TestMethod]
    public void PutAndGet_LongText_Found()
    {
        var words = new SimpleHashTable<string, int>();
        for (int i = 1; i <= 1000; i++)
        {
            words.Put("Renaissance art and science " + i, i);
        }
        for (int i = 1; i <= 1000; i++)
        {
            Assert.AreEqual(i, words.Get("Renaissance art and science " + i));
        }
    }
}