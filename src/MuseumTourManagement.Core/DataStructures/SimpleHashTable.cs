namespace MuseumTourManagement.Core.DataStructures
{
    //based on Cormen et al. (2009) section 11.2, hashing with chaining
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
        private Node?[] _buckets;
        private int _size;

        public SimpleHashTable(int capacity = DefaultCapacity)
        {
            if (capacity < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1");
            }
            _buckets = new Node?[capacity];
            _size = 0;
        }

        //how many tours are stored in the table
        public int Count => _size;

        //how many buckets there are right now (useful to watch it resize)
        public int Capacity => _buckets.Length;

        //the remainder decides which bucket the key goes in
        private int BucketOf(TKey key)
        {
            int index = key.GetHashCode() % _buckets.Length;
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
                Resize();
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
                    return true;
                }
                previous = node; //move both pointers one step along
                node = node.Next;
            }
            return false; //was not there
        }

        //based on Cormen et al. (2009) section 17.4, doubling the table when it gets full
        //O(n) but rare, doubles the array and puts every tour back in
        private void Resize()
        {
            Node?[] oldBuckets = _buckets;
            _buckets = new Node?[oldBuckets.Length * 2];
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