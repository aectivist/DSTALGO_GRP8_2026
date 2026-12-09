using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject_DSTALGO
{
    //QueueADT
    class ListArrayADT<T> 
    {
        private T[] array;
        private int count;

        public ListArrayADT(int capacity)
        {
            array = new T[capacity];
            count = 0;
        }

        public void Add(T item)
        {
            if (count == array.Length)
            {
                throw new Exception("List is full!");
            }

            array[count] = item;
            count++;
        }

        public void Set(int i, T item)
        {
            if (i < 0 || i >= count)
            {
                throw new Exception("Invalid index!");

            } else
            {
                array[i] = item;
            }
        }

        public void Insert(int index, T item)
        {
            if (count == array.Length)
            {
                throw new Exception("List is full!");
            }

            if (index < 0)
            {
                throw new Exception("Invalid index!");
            }

            if (index > count)
            {
                throw new Exception("Invalid index!");
            }

            for (int i = count; i > index; i--)
            {
                array[i] = array[i - 1];
            }

            array[index] = item;
            count++;
        }

        public void Remove(int index)
        {
            if (IsEmpty())
            {
                throw new Exception("List is empty!");
            }

            if (index < 0)
            {
                throw new Exception("Invalid index!");
            }

            if (index >= count)
            {
                throw new Exception("Invalid index!");
            }

            for (int i = index; i < count - 1; i++)
            {
                array[i] = array[i + 1];
            }

            count--;
            array[count] = default(T);
        }

        public int Find(T item)
        {
            for (int i = 0; i < count; i++)
            {
                if (array[i].Equals(item))
                {
                    return i;
                }
            }
            return -1;
        }

        public void Display()//wdym by this kim T~T
        {
            if (IsEmpty())
            {
                throw new Exception("List is empty!");
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(array[i]);
            }
        }

        public T Get(int index)
        {
            if (index < 0 || index >= count)
            {
                throw new Exception("Invalid index!");
            }

            return array[index];
        }

        public int Count()
        {
            return count;
        }

        public bool IsEmpty()
        {
            return count == 0;
        }

        public bool IsFull()
        {
            return count == array.Length;
        }
    }

    internal class QueueADT<T>
    {
        private T[] items;
        private int front;
        private int rear;
        private int count;
        public QueueADT(int size)
        {
            items = new T[size];
            front = 0;
            rear = -1;
            count = 0;
        }
        public void Enqueue(T item)
        {
            if (count == items.Length)
            {
                throw new InvalidOperationException("Queue is full");
            }
            rear = (rear + 1) % items.Length;
            items[rear] = item;
            count++;
        }
        public T Dequeue()
        {
            if (count == 0)
            {
                throw new InvalidOperationException("Queue is empty");
            }
            T item = items[front];
            front = (front + 1) % items.Length;
            count--;
            return item;
        }

        public void Display()
        {
            if (IsEmpty())
            {
                throw new Exception("List is empty!");
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(items[(front + i) % items.Length]);
            }
        }

        public T Peek()
        {
            if (count == 0)
            {
                throw new InvalidOperationException("Queue is empty");
            }
            return items[front];
        }
        public bool IsEmpty()
        {
            return count == 0;
        }
        public int Count()
        {
            return count;
        }
        public int FindIndex(T item)
        {
            for (int i = 0; i < count; i++)
            {
                int actualIndex = (front + i) % items.Length;
                if(items[actualIndex].Equals(item))
                {
                    return i;
                }
            }
            return -1;
        }
        public T Find(int index)
        {
            if (index < 0 || index >= count)
            {
                throw new InvalidOperationException("Invalid index");
            }

            int actualIndex = (front + index) % items.Length;

            return items[actualIndex];
        }
    }

    internal class StackADT<T>
    {
        private T[] items;
        private int top;
        public StackADT(int size)
        {
            items = new T[size];
            top = -1;
        }
        public void Push(T item)
        {
            if (top == items.Length - 1)
            {
                throw new InvalidOperationException("Stack is full");
            }
            items[++top] = item;
        }
        public T Pop()
        {
            if (top == -1)
            {
                throw new InvalidOperationException("Stack is empty");
            }
            return items[top--];
        }
        public T Peek()
        {
            if (top == -1)
            {
                throw new InvalidOperationException("Stack is empty");
            }
            return items[top];
        }
        public bool IsEmpty()
        {
            return top == -1;
        }
        public int Count()
        {
            return top + 1;
        }
        public bool IsFull()
        {
            return top == items.Length - 1;
        }
        public int Find(T item)
        {
            for (int i = 0; i <= top; i++)
            {
                if (items[i].Equals(item))
                {
                    return i;
                }
            }
            return -1;
        }
        public T Get(int index)
        {
            if (index < 0 || index > top)
            {
                throw new InvalidOperationException("Invalid index");
            }
            return items[index];
        }

    }

}
