using System.Collections;

namespace DoublyLinkedList_T_DIY_CircularLinkedList_T_DIY.Model
{
    public class CircularLinkedList<T>: IEnumerable<T>
    {
        public Item<T> Head { get; set; }
        //public Item<T> Tail { get; set; }
        public int Count { get; set; }
        public CircularLinkedList(){ Head = null; /*Tail = null;*/ Count = 0; }
        public CircularLinkedList(T data)
        {
            SetHeadItem(data);
        }


        public void Add(T data)
        {
            if(Count == 0)
            {
                SetHeadItem(data);
                return;
            }
            var item = new Item<T>(data);

            item.Next = Head;
            item.Previous = Head.Previous;
            Head.Previous.Next = item;
            Head.Previous = item;
            Count++;
        }

        public void Delete(T data)
        {
            if (Head.Data.Equals(data))
            {
                Head.Next.Previous = Head.Previous;
                Head.Previous.Next = Head.Next;
                Count--;
                Head = Head.Next;
            }
            var current = Head;
            for(int i = Count; i >= 0; i--)
            {
                if (current != null && current.Data.Equals(data))
                {
                    current.Next.Previous = current.Previous;
                    current.Previous.Next = current.Next;
                    Count--;
                    return;
                }
                else
                {
                    current = current.Next;
                }
            }
        }
        private void SetHeadItem(T data)
        {
            Head = new Item<T>(data);
            Head.Next = Head;
            Head.Previous = Head;
            //Tail = item;
            Count = 1;
        }

        public IEnumerator GetEnumerator()
        {
            var current = Head;
            for(int i = 0; i < Count; i++)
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
