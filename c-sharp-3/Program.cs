using System;
using System.Collections.Generic;
using System.Threading;
using System.Linq;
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
        static int[] DistributeTasks(int totalItems, int threadsCount)
        {
            int[] distribution = new int[threadsCount];
            int baseCount = totalItems / threadsCount;
            int remainder = totalItems % threadsCount;
            for (int i = 0; i < threadsCount; i++)
            {
                distribution[i] = baseCount + (i < remainder ? 1 : 0);
            }
            return distribution;
        } 
        static void Main(string[] args)
        {
            const int totalItems = 15;  
            const int capacity = 5;     
            const int numProducers = 2; 
            const int numConsumers = 2; 
            Storage storage = new Storage(capacity);
            int[] producerLimits = DistributeTasks(totalItems, numProducers);
            int[] consumerLimits = DistributeTasks(totalItems, numConsumers);
            Thread[] producerThreads = new Thread[numProducers];
            Thread[] consumerThreads = new Thread[numConsumers];
            for (int i = 0; i < numProducers; i++)
            {
                int id = i + 1;
                Producer p = new Producer($"Виробник-{id}", storage, producerLimits[i]);
                Producer p2 = new Producer("Виробник-2", storage, 5);
                producerThreads[i] = new Thread(p.Work);
                Console.WriteLine($"Виробник-{id} створить: {producerLimits[i]} деталей");
            } 
            for (int i = 0; i < numConsumers; i++)
            {
                int id = i + 1;
                Consumer c = new Consumer($"Споживач-{id}", storage, consumerLimits[i]);
                consumerThreads[i] = new Thread(c.Work);
                Console.WriteLine($"Споживач-{id} використає: {consumerLimits[i]} деталей"); 
            }
            foreach (var t in producerThreads) t.Start();
            foreach (var t in consumerThreads) t.Start();
            foreach (var t in producerThreads) t.Join();
            foreach (var t in consumerThreads) t.Join();
            Console.WriteLine("Усі потоки завершили роботу");
        }
    }
}