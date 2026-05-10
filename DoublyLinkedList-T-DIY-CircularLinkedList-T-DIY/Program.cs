using DoublyLinkedList_T_DIY_CircularLinkedList_T_DIY.Model;

namespace DoublyLinkedList_T_DIY_CircularLinkedList_T_DIY
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var circle = new CircularLinkedList<int>();
            circle.Add(1);
            circle.Add(2);
            circle.Add(3);
            circle.Add(4);
            circle.Add(5);
            foreach (var item in circle)
            {

                Console.WriteLine(item);
            }
            circle.Delete(3);
            foreach (var item in circle)
            {

                Console.WriteLine(item);
            }
        }










            //    var list = new DuplexLinkedList<int>();
            //    list.Add(1);
            //    list.Add(2);
            //    list.Add(3);
            //    list.Add(4);
            //    list.Add(5);
            //    foreach (var item in list)
            //    {
            //        Console.WriteLine(item);
            //    }
            //    var listReversed = list.Reverse();
            //    foreach (var item in listReversed)
            //    {
            //        Console.WriteLine(item);
            //    }
            //    Console.WriteLine(list.Count);
            //    Console.WriteLine(list.Head);
            //    list.Delete(1);
            //    Console.WriteLine(list.Head);
            //    list.Delete(2);
            //    Console.WriteLine(list.Head);
            //    list.Delete(7);
            //    Console.WriteLine(list.Head);
            //}
        }
    }
