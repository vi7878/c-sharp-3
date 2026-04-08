using System;
using System.Collections.Generic;
using System.Threading;
namespace ProducerConsumerTasks
{
    class Storage
    {
        private Queue<string> queue = new Queue<string>();
        private SemaphoreSlim empty; 
        private SemaphoreSlim full; 
        private SemaphoreSlim mutex;
        public Storage(int capacity)
        {
            empty = new SemaphoreSlim(capacity, capacity);
            full = new SemaphoreSlim(0, capacity);
            mutex = new SemaphoreSlim(1, 1);
        }
        public void Put(string item, string producerName) 
        {
            empty.Wait(); 
            mutex.Wait(); 
            queue.Enqueue(item);
            Console.WriteLine($"{producerName} виробив: [{item}]. У сховищі: {queue.Count}");
            mutex.Release(); 
            full.Release();  
        }
        public void Get(string consumerName)
        {
            full.Wait();  
            mutex.Wait(); 
            string item = queue.Dequeue();
            Console.WriteLine($"{consumerName} спожив: [{item}]. У сховищі: {queue.Count}");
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
                string itemToPut = $"{_name}-деталь_{i}";
                _storage.Put(itemToPut, _name);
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
    class Program
    {
        static void Main(string[] args)
        {
            Storage storage = new Storage(capacity: 5);
            Producer p1 = new Producer("Виробник-1", storage, 10);
            Producer p2 = new Producer("Виробник-2", storage, 5);
            Consumer c1 = new Consumer("Споживач-1", storage, 8);
            Consumer c2 = new Consumer("Споживач-2", storage, 7);
            Thread threadP1 = new Thread(p1.Work);
            Thread threadP2 = new Thread(p2.Work);
            Thread threadC1 = new Thread(c1.Work);
            Thread threadC2 = new Thread(c2.Work);
            threadP1.Start();
            threadP2.Start();
            threadC1.Start();
            threadC2.Start();
            threadP1.Join();
            threadP2.Join();
            threadC1.Join();
            threadC2.Join();
            Console.WriteLine("Усі потоки завершили роботу");
        }
    }
}