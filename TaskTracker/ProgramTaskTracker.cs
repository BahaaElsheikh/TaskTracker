using Microsoft.VisualBasic.FileIO;

namespace TaskTracker
{


    class ProgramTaskTracker
    {
        
        public  class Task
        {
            public  string ?Title { get; set; }
            public  int ?id{ get; set; }
            public  bool complete{ get; set; }

         public Task(string n , int i,bool comp = false)
            {
                Title = n;
                id = i; 
                complete= comp;
            }
            
        };

        static Task[] tasks = new Task[100];
        static int count = 0;

        static void Main() {

             Console.WriteLine($"\n========== Welcome To Task Manager =========\n");
            while (true)
            {
                Console.WriteLine($"\n========== Main Menu =========\n");
                Console.WriteLine("""
                Enter a Number from 1-5 :

                1=> Add Task
                2=> view All Tasks
                3=> Mark Task Completed
                4=> Remove Task
                5=> Exit
                """);
                Console.WriteLine($"\n===================\n");

                string? c;
                c = Console.ReadLine();

                switch (c)
                {
                    case "1":
                        //add task 
                        Addtask();
                        break;
                    case "2":
                        ViewTasks();
                        break;
                    case "3":
                        MarkTask();
                        break;
                    case "4":
                        RemoveTask();
                        break;
                    case "5":
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid Number");
                        break;

                }

            }
        }


        static void Addtask()
        {
            Console.WriteLine($"Enter Task {count+1} Name");

          string Title = Console.ReadLine() ?? "0";
          tasks[count] = new Task(Title , count);
         Console.WriteLine($"Task {count+1} Added Successfully \n");
            count++;
        }

        static void ViewTasks( ){
            if (count == 0 )
            {
                
            Console.WriteLine("There is No Any Tasks Yet !! ");
                return; 
            }
            Console.WriteLine($"\n======== My Tasks ===========\n");
            Console.WriteLine("{0,33}","_");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("{0,-3}: {1,-20} {2,8}", tasks[i].id, tasks[i].Title, tasks[i].complete ? "|X|" : "|_|" );
            }

                Console.WriteLine($"\n===================\n");
        }

        static Task Search(int id )
        {
            for (int i = 0; i < count; i++)
            {
                if (tasks[i].id == id && tasks[i]!=null)
                {
                    return tasks[i];
                }
            }
            return null;
        }

        static void MarkTask()
        {
            int id;
            while (true)
            {
            Console.WriteLine("Enter the Task id \n");
                if (int.TryParse(Console.ReadLine(), out id)) break;
                Console.WriteLine("Invalid ID. Try again.");
            }

            Task Choosen = Search(id);
            Choosen.complete = true;
            //tasks[id].complete = true;
            Console.WriteLine($"Task {tasks[id].Title} Has been Marked Completed Successfully \n");

        }
        static void RemoveTask()
        {
            int id;
            while (true)
            {
                Console.WriteLine("Enter the Task id \n");
                if (int.TryParse(Console.ReadLine(), out id)) break;
                Console.WriteLine("Invalid ID. Try again.");
            }

            for (int i = 0; i < count; i++)
            {
                if (tasks[i] != null && tasks[i].id == id)
                {
                    Console.WriteLine($"Task {tasks[i].Title} Has been Removed Successfully \n");
                    tasks[i] = null ;
                    Shrink(id);
                    break; 
                }
            }

        }

        static void Shrink(int x)
        {
            for (int i = x;i < count; i++)
            {
                tasks[i] = tasks[i + 1];
            }
            count--;
            tasks[count] = null;
        }


    }




}