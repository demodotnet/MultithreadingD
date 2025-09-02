using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MultithreadingD
{
    class myclass
    {
        public void method1()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("method1 is executed:" + i);
            }
        }
        public void method2()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("method2 is executed:" + i);
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {

            myclass obj = new myclass();
            ThreadStart ts1 = new System.Threading.ThreadStart(obj.method1);
            Thread thr1 = new System.Threading.Thread(ts1);
            thr1.Start();
           ThreadStart ts2 = new System.Threading.ThreadStart(obj.method2);
            Thread thr2 = new System.Threading.Thread(ts2);
            thr2.Start();


            /*
             * Thread: is an independent path of execution in a program.
             * Each thread has its own call stack, local variables, and program counter.
             * Threads can run concurrently, allowing multiple operations to be performed simultaneously.
             * Multithreading can improve the performance of applications by utilizing multiple CPU cores.
             * multithreading is a proccess of executing multiple threads simultaneously.
             * 
             * Purpose of Multithreading:
             * 1. Responsiveness: Multithreading can help keep an application responsive by allowing it to perform background tasks without blocking the main thread.
             * 2. Resource Sharing: Threads within the same process share the same memory space, allowing them to easily share data and resources.
             * 3. Improved Performance: By utilizing multiple threads, applications can take advantage of multi-core processors to perform tasks in parallel, leading to improved performance.
             * 4. Simplified Program Structure: Multithreading can simplify the structure of a program by allowing different tasks to be handled by separate threads.
             * 5. Scalability: Multithreading can help applications scale better by allowing them to handle more tasks simultaneously.
             * 6. Asynchronous Programming: Multithreading is often used in asynchronous programming to perform tasks in the background while allowing the main thread to continue executing.
             * 7. Real-time Processing: Multithreading is essential for real-time applications that require immediate processing of data, such as video games and simulations.
             * 8. Improved User Experience: Multithreading can enhance the user experience by allowing applications to perform tasks in the background without interrupting the user's interaction with the application.
             * 9. Efficient Resource Utilization: Multithreading can help optimize the use of system resources by allowing multiple threads to share the same resources, such as CPU and memory.
             * 10. Parallel Processing: Multithreading enables parallel processing, allowing multiple tasks to be executed simultaneously, which can significantly reduce the time required to complete complex operations.
             * 11. Background Processing: Multithreading allows for background processing of tasks, such as file I/O or network communication, without blocking the main thread.
             * 12. Improved Throughput: By utilizing multiple threads, applications can achieve higher throughput, allowing them to process more tasks in a given time frame.
             * Whenever we want to execute multiple tasks simultaneously or perform background operations without blocking the main thread.
             * 
             * what can we do using a thread?
             * By using threads, we can: start method execution, pause execution, resume execution, and stop execution.
             * 1. Execute code concurrently: Threads can run independently, allowing multiple tasks to be performed simultaneously.
             * 2. Share data and resources: Threads within the same process share the same memory space, allowing them to easily share data and resources.
             * 3. Perform background tasks: Threads can be used to perform tasks in the background, such as file I/O or network communication, without blocking the main thread.
             * 4. Improve application responsiveness: By using threads, applications can remain responsive to user input while performing background tasks.
             * 5. Utilize multi-core processors: Threads can take advantage of multiple CPU cores to perform tasks in parallel, leading to improved performance.
             * 6. Simplify program structure: Threads can help simplify the structure of a program by allowing different tasks to be handled by separate threads.
             * 7. Implement asynchronous programming: Threads are often used in asynchronous programming to perform tasks in the background while allowing the main thread to continue executing.
             * 
             * what is the base class library for multithreading in C#?
             * The base class library for multithreading in C# is the System.Threading namespace.
             * How to create a user-defined thread in C#?
             * Thread thr1=new Thread();
             * here thr1 is a user-defined thread. or thread object.
             * 
             * Thread:
             * Thread is a class in the System.Threading namespace that represents a thread of execution in a program.
             * With in thread class we have
             * 1)start():it is a method of thread class which is used to start the execution of a thread.
             * 2)sleep():it is a method of thread class which is used to pause the execution of a thread for a specified amount of time.
             * 3)join():it is a method of thread class which is used to block the calling thread until the thread on which join() is called has completed its execution.
             * 4)currentThread:it is a property of thread class which is used to get the currently executing thread.
             * 5)abort():it is a method of thread class which is used to terminate a thread.
             * 6)threadState:it is a property of thread class which is used to get the current state of a thread.
             * 
             * How to initate method to a thread?
             * we can write in 2 ways"
             * 1)by using threadStart delegate.
             * we can initiate method to a thread by using threadStart delegate.
             * step1:creating object for threadStart delegate and initiating method to it.
             * ThreadStart ts=new ThreadStart(methodName);
             * here methodName is the name of the method which we want to initiate to a thread.
             * threadstart is a delegate which is used to initiate method to a thread.
             * step2:creating object for thread class and passing threadStart delegate object to it.
             * Thread thr1=new Thread(ts);
             * here thr1 is a user-defined thread. or thread object.
             * 
             * without using threadStart delegate:
             * Thread thr1=new Thread(methodName);
             * how to invoke a thread?
             * we can invoke a thread by using start() method of thread class.
             * thr1.start();
             * Start() method is used to start the execution of a thread.
             * Implementation of multithreading in C#:
             * step1:defining a class
             * step2:defining a method in the class
             * step3:creating thresdStart delegate object and initiating method to it.
             * step4:creating thread object and passing threadStart delegate object to it.
             * step5:invoking a thread by using start() method of thread class.
             * 
             * 
             * 
             */

        }
    }
}
