using System;
using System.Collections.Generic;
using System.Linq;

namespace Treshhold.DataStrucures
{
    //Queues operate under the FIFO principal

    //Example

    /* P1
     * A B C D
     * P2
     * E F G H
     * P3
     * I J K L
     * P4
     * M N O P  
     */
    class TPriorityQueue<T>
    {

        private SortedDictionary<int, TQueue<T>> _priorityMap = new SortedDictionary<int, TQueue<T>>();

        //returns sum of all elements of all queues in the priority map
        public int Count => _priorityMap.Values.Sum(q => q.Count);


        //add to front of queue
        public void Enqueue(T item, int priority)
        {
            if (!_priorityMap.ContainsKey(priority))
            {
                _priorityMap[priority] = new TQueue<T>();
            }
            _priorityMap[priority].Enqueue(item);
        }



        //returns and removes front element of queue with highest piority
        public T Dequeue()
        {
            if (_priorityMap.Count == 0)
            {
                throw new InvalidOperationException("Queue is empty");
            }

            var highestPriority = _priorityMap.Keys.Max();
            var highestPriorityQueue = _priorityMap[highestPriority];

            T item = highestPriorityQueue.Dequeue();


            //Remove queue with highest priority if it has no elements
            if (highestPriorityQueue.Count == 0)
            {
                _priorityMap.Remove(highestPriority);
            }

            return item;


        }

        //only returns front element of queue with highest piority
        public T Peek()
        {
            if (_priorityMap.Count == 0)
            {
                throw new InvalidOperationException("Queue is empty");
            }

            var highestPriority = _priorityMap.Keys.Max();
            var highestPriorityQueue = _priorityMap[highestPriority];

            return highestPriorityQueue.Peek();
        }

        //Clears all queues
        public void Clear()
        {
            _priorityMap.Clear();
        }

        public bool Contains(T value)
        {
            foreach (KeyValuePair<int, TQueue<T>> kvp in _priorityMap)
            {
                if (kvp.Value.Contains(value))
                {
                    return true;
                }
            }
            return false;
        }
    } 
}