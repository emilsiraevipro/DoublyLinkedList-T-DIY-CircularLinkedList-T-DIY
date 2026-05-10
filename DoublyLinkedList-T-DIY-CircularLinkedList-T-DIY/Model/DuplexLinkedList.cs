using System.Collections;

namespace DoublyLinkedList_T_DIY_CircularLinkedList_T_DIY.Model
{
    public class DuplexLinkedList<T>: IEnumerable<T>
    {
        public Item<T> Head { get; set; }
        public Item<T> Tail { get; set; }
        public int Count { get; set; }
        public DuplexLinkedList()
        {
        }
        public DuplexLinkedList(T data)
        {
            var item = new Item<T>(data);
            Head = item;
            Tail = item;
            Count = 1;
        }
        public void Add(T data)
        {
            if(Count == 0)
            {
                Head = new Item<T>(data);
                Tail = Head;
                Count = 1;
                return;
            }
            var item = new Item<T>(data);
            Tail.Next = item;
            item.Previous = Tail;
            Tail = item;
            Count++;
            return;
        }
        public void Delete(T data)
        {
            if(Count == 1)
            {
                Head = null;
                Tail = null;
                Count = 0;
                return;
            }
            var current = Head;

            while(current != null)
            {
                if (current.Data.Equals(data))
                {
                    if (Head.Data.Equals(data))
                    {
                        Head = Head.Next;
                        return;
                    }
                    current.Previous.Next = current.Next;
                    current.Next.Previous = current.Previous;
                    Count--;
                    return;
                }
                    current = current.Next;
            }
        }

        public DuplexLinkedList<T> Reverse()
        {
            var result = new DuplexLinkedList<T>();
            var current = Tail;
            //var last = Tail;
            while(current != null)
            {
                result.Add(current.Data);
                current = current.Previous;
            }
            return result; 
            
            
        }

        public IEnumerator GetEnumerator()
        {
            var current = Head;
            while(current != null)
            {
                yield return current;
                current = current.Next;
            }

        }
        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return (IEnumerator<T>)GetEnumerator();
        }

    }
}
