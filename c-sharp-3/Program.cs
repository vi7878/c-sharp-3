using System;
using System.Collections.Generic;
using System.Threading;
namespace ProducerConsumerTasks
{
    class Storage
    {
        private Queue<int> queue = new Queue<int>();
        private SemaphoreSlim empty; 
        private SemaphoreSlim full; 
        private SemaphoreSlim mutex;
        public Storage(int capacity)
        {
            empty = new SemaphoreSlim(capacity, capacity);
            full = new SemaphoreSlim(0, capacity);
            mutex = new SemaphoreSlim(1, 1);
        }
        public void Put(int item, string producerName)
        {
            empty.Wait(); 
            mutex.Wait(); 
            queue.Enqueue(item);
            Console.WriteLine($"{producerName} виробив: {item}. У сховищі: {queue.Count}");
            mutex.Release(); 
            full.Release();  
        }
        public void Get(string consumerName)
        {
            full.Wait();  
            mutex.Wait(); 
            int item = queue.Dequeue();
            Console.WriteLine($"{consumerName} спожив: {item}. У сховищі: {queue.Count}");
            mutex.Release(); 
            empty.Release(); 
        }
    }
}