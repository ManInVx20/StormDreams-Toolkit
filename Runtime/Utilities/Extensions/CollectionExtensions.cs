using System;
using System.Collections.Generic;

using Random = UnityEngine.Random;

namespace StormDreams.Toolkit.Utilities
{
    public static class CollectionExtensions
    {
        /// <summary>Returns true when the list is null or has no elements.</summary>
        public static bool IsNullOrEmpty<T>(this IReadOnlyCollection<T> collection) => collection == null || collection.Count == 0;

        /// <summary>Shuffles the list in place using Fisher-Yates.</summary>
        public static void Shuffle<T>(this IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int swapIndex = Random.Range(0, i + 1);

                (list[i], list[swapIndex]) = (list[swapIndex], list[i]);
            }
        }

        /// <summary>Returns a random element. Throws if the list is empty.</summary>
        public static T RandomElement<T>(this IReadOnlyList<T> list)
        {
            if (list.Count == 0)
            {
                throw new InvalidOperationException("Cannot pick a random element from an empty list.");
            }

            return list[Random.Range(0, list.Count)];
        }

        /// <summary>Removes the element at the index by swapping in the last element. O(1) but does not keep order.</summary>
        public static void RemoveAtSwapBack<T>(this List<T> list, int index)
        {
            int lastIndex = list.Count - 1;

            list[index] = list[lastIndex];
            list.RemoveAt(lastIndex);
        }

        /// <summary>Adds the item only if the list does not contain it. Returns true when added.</summary>
        public static bool AddUnique<T>(this List<T> list, T item)
        {
            if (list.Contains(item))
            {
                return false;
            }

            list.Add(item);

            return true;
        }

        /// <summary>Returns the value for the key, or adds and returns a new value created by the factory.</summary>
        public static TValue GetOrAdd<TKey, TValue>(
            this Dictionary<TKey, TValue> dictionary,
            TKey key,
            Func<TKey, TValue> factory)
        {
            if (!dictionary.TryGetValue(key, out TValue value))
            {
                value = factory(key);
                dictionary.Add(key, value);
            }

            return value;
        }
    }
}
