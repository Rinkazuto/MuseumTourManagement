using MuseumTourManagement.Core.Models;

namespace MuseumTourManagement.Core.DataStructures
{
    //groups the tours by one word (a theme or a language) so a search only looks at one group
    //it is a hash table of hash tables, the word finds the group and the TourId finds the tour inside it
    public class TourIndex
    {
        private readonly SimpleHashTable<string, SimpleHashTable<int, Tour>> _groups = new SimpleHashTable<string, SimpleHashTable<int, Tour>>();

        //how many different words there are
        public int GroupCount => _groups.Count;

        //O(1) on average, makes the group if it is the first tour with this word
        public void Add(string? word, Tour t)
        {
            string key = word ?? ""; //theme and language can be empty in the database
            if (!_groups.ContainsKey(key))
            {
                _groups.Put(key, new SimpleHashTable<int, Tour>());
            }
            _groups.Get(key).Put(t.TourId, t);
        }

        //O(1) on average, deletes the group too if that was the last tour in it
        public void Remove(string? word, int tourId)
        {
            string key = word ?? "";
            if (!_groups.ContainsKey(key))
            {
                return;
            }
            SimpleHashTable<int, Tour> group = _groups.Get(key);
            group.Remove(tourId);
            if (group.Count == 0)
            {
                _groups.Remove(key);
            }
        }

        //how many tours have this word, O(1) on average
        public int CountOf(string word)
        {
            if (!_groups.ContainsKey(word))
            {
                return 0;
            }
            return _groups.Get(word).Count;
        }

        //every tour with this word, O(g) where g is the size of the group
        public Tour[] GetTours(string word)
        {
            if (!_groups.ContainsKey(word))
            {
                return new Tour[0];
            }
            return _groups.Get(word).GetAllValues();
        }
    }
}