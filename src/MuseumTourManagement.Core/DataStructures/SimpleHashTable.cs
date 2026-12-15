namespace MuseumTourManagement.Core.DataStructures
{
    //base from Eissa (2025a) week 4 slides 13 to 16 and Cormen et al. (2009) section 11.2
    //we added Remove, growing, shrinking, our own text hash, the checks and the stats
    //hash table using separate chaining, every bucket is a linked list of nodes
    public class SimpleHashTable<TKey, TValue> where TKey : notnull
    {
        //one box in a chain
        private class Node
        {
            public TKey Key;
            public TValue Value;
            public Node? Next;
            public Node(TKey key, TValue value)
            {
                Key = key;
                Value = value;
            }
        }

        private const int DefaultCapacity = 16;
        private const double MaxLoad = 0.75; //grow when the table would be over 75% full
        private const double MinLoad = 0.25; //Shrink when the table is under 25% full
        private readonly int _startCapacity; //never shrink below this
        private Node?[] _buckets;
        private int _size;

        public SimpleHashTable(int capacity = DefaultCapacity)
        {
            if (capacity < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1");
            }
            _buckets = new Node?[capacity];
            _startCapacity = capacity;
            _size = 0;
        }

        //how many tours are stored in the table
        public int Count => _size;

        //how many buckets there are right now (useful to watch it resize)
        public int Capacity => _buckets.Length;

        //how full the table is, it never goes over 0.75
        public double LoadFactor => (double)_size / _buckets.Length;

        //most nodes in one bucket, so the most steps Get can take, O(n + capacity)
        public int LongestChain()
        {
            int longest = 0;
            for (int b = 0; b < _buckets.Length; b++)
            {
                int length = 0;
                Node? node = _buckets[b];
                while (node != null)
                {
                    length++;
                    node = node.Next;
                }
                if (length > longest)
                {
                    longest = length;
                }
            }
            return longest;
        }

        //based on Cormen et al. (2009) section 11.3, turning text into a number
        //every letter and its position changes the result, O(length of the text)
        private static int HashOf(TKey key)
        {
            if (key is string text)
            {
                int hash = 0;
                for (int i = 0; i < text.Length; i++)
                {
                    hash = unchecked(hash * 31 + text[i]); //it can go past the int limit, thats fine
                }
                return hash;
            }
            return key.GetHashCode(); //for an int this is just the number itself
        }

        //the remainder decides which bucket the key goes in
        private int BucketOf(TKey key)
        {
            int index = HashOf(key) % _buckets.Length;
            if (index < 0)
            {
                index = -index; //hash codes can be negative so flip it to positive
            }
            return index;
        }

        //O(1) on average, O(n) if everything lands in one bucket
        public void Put(TKey key, TValue value)
        {
            int index = BucketOf(key);
            Node? node = _buckets[index];
            //key already exists so just update its value
            while (node != null)
            {
                if (node.Key.Equals(key))
                {
                    node.Value = value;
                    return;
                }
                node = node.Next;
            }
            //adding one more would make it too full so grow it first
            if ((double)(_size + 1) / _buckets.Length > MaxLoad)
            {
                Resize(_buckets.Length * 2);
                index = BucketOf(key); //array changed size so work out the bucket again
            }
            //add the new node at the front of the chain
            Node newNode = new Node(key, value);
            newNode.Next = _buckets[index];
            _buckets[index] = newNode;
            _size++;
        }

        //O(1) on average, throws if the key is not there so check ContainsKey first
        public TValue Get(TKey key)
        {
            Node? node = _buckets[BucketOf(key)];
            while (node != null)
            {
                if (node.Key.Equals(key))
                {
                    return node.Value;
                }
                node = node.Next;
            }
            throw new KeyNotFoundException("Key not found: " + key);
        }

        //same loop as Get but returns true/false instead of throwing
        public bool ContainsKey(TKey key)
        {
            Node? node = _buckets[BucketOf(key)];
            while (node != null)
            {
                if (node.Key.Equals(key))
                {
                    return true;
                }
                node = node.Next;
            }
            return false;
        }

        //O(1) on average, returns true if something is removed
        public bool Remove(TKey key)
        {
            int index = BucketOf(key);
            Node? node = _buckets[index];
            Node? previous = null; //the node just before 'node'
            while (node != null)
            {
                if (node.Key.Equals(key))
                {
                    if (previous == null)
                    {
                        _buckets[index] = node.Next; //first in the chain so the bucket starts at the next one
                    }
                    else
                    {
                        previous.Next = node.Next; //the one before skips over it
                    }
                    _size--;
                    //mostly empty now so halve it
                    if (_buckets.Length > _startCapacity && LoadFactor < MinLoad)
                    {
                        Resize(_buckets.Length / 2);
                    }
                    return true;
                }
                previous = node; //move both pointers one step along
                node = node.Next;
            }
            return false; //was not there
        }

        //based on Cormen et al. (2009) section 17.4, doubling the table when it gets full and halving when nearly empty
        //O(n) but rare, makes the new array and puts everything back in
        private void Resize(int newCapacity)
        {
            Node?[] oldBuckets = _buckets;
            _buckets = new Node?[newCapacity];
            _size = 0; //'Put' counts them again
            for (int i = 0; i < oldBuckets.Length; i++)
            {
                Node? node = oldBuckets[i];
                while (node != null)
                {
                    Put(node.Key, node.Value); //Re-hash with new size
                    node = node.Next;
                }
            }
        }

        //O(n + capacity), gives back every value in bucket order
        public TValue[] GetAllValues()
        {
            TValue[] result = new TValue[_size];
            int i = 0;
            for (int b = 0; b < _buckets.Length; b++)
            {
                Node? node = _buckets[b];
                while (node != null)
                {
                    result[i] = node.Value;
                    i++;
                    node = node.Next;
                }
            }
            return result;
        }
    }
}