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
    class Producer
    {
        private readonly Storage _storage;
        private readonly string _name;
        private readonly int _itemsToProduce;
        public Producer(string name, Storage storage, int itemsToProduce)
        {
            _name = name;
            _storage = storage;
            _itemsToProduce = itemsToProduce;
        }
        public void Work()
        {
            for (int i = 1; i <= _itemsToProduce; i++)
            {
                _storage.Put(i, _name);
            }
        }
    }
    class Consumer
    {
        private readonly Storage _storage;
        private readonly string _name;
        private readonly int _itemsToConsume;
        public Consumer(string name, Storage storage, int itemsToConsume)
        {
            _name = name;
            _storage = storage;
            _itemsToConsume = itemsToConsume;
        }
        public void Work()
        {
            for (int i = 1; i <= _itemsToConsume; i++)
            {
                _storage.Get(_name);
            }
        }
    }
}