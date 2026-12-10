// GC.GetAllocatedBytesForCurrentThread counts managed allocations on the calling thread, including large objects.
using System;
using System.Threading;

byte[][] small = new byte[128][];
long smallBefore = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < small.Length; i++) small[i] = new byte[32 + (i & 15)];
long smallAfter = GC.GetAllocatedBytesForCurrentThread();
GC.KeepAlive(small);

long largeBefore = GC.GetAllocatedBytesForCurrentThread();
byte[] large = new byte[100_000];
long largeAfter = GC.GetAllocatedBytesForCurrentThread();
GC.KeepAlive(large);

long workerBytes = 0;
var worker = new Thread(() =>
{
    byte[][] values = new byte[256][];
    long before = GC.GetAllocatedBytesForCurrentThread();
    for (int i = 0; i < values.Length; i++) values[i] = new byte[512];
    workerBytes = GC.GetAllocatedBytesForCurrentThread() - before;
    GC.KeepAlive(values);
});

long mainBeforeWorker = GC.GetAllocatedBytesForCurrentThread();
worker.Start();
worker.Join();
long mainAfterWorker = GC.GetAllocatedBytesForCurrentThread();

Console.WriteLine("small allocations " + (smallAfter > smallBefore));
Console.WriteLine("large allocation " + (largeAfter > largeBefore));
Console.WriteLine("worker allocations " + (workerBytes > 0));
Console.WriteLine("thread isolation " + (mainAfterWorker - mainBeforeWorker < workerBytes));
Console.WriteLine("main monotonic " + (mainAfterWorker >= mainBeforeWorker));
