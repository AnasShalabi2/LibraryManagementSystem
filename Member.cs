using System;

namespace LibrarySystem
{
    public abstract class Member
    {
        public int Id;
        public string Name;
        public string Phone;
        public Book[] BorrowedBooks;
        public int BorrowIndex;

        public Member(int id, string name, string phone)
        {
            Id = id;
            Name = name;
            Phone = phone;
            BorrowedBooks = new Book[10];
            BorrowIndex = 0;
        }

        public void BorrowBook(Book book)
        {
            if (BorrowIndex >= GetMaxBorrowLimit())
            {
                Console.WriteLine("Cannot borrow more books, limit reached!");
                return;
            }

            if (book.IsBorrowed)
            {
                Console.WriteLine("Book is already borrowed!");
                return;
            }

            BorrowedBooks[BorrowIndex] = book;
            BorrowIndex++;
            book.IsBorrowed = true;
            Console.WriteLine($"{Name} borrowed {book.Title}");
        }

        public void ReturnBook(Book book)
        {
            for (int i = 0; i < BorrowIndex; i++)
            {
                if (BorrowedBooks[i].Id == book.Id)
                {
                    for (int j = i; j < BorrowIndex - 1; j++)
                    {
                        BorrowedBooks[j] = BorrowedBooks[j + 1];
                    }
                    BorrowIndex--;
                    book.IsBorrowed = false;
                    Console.WriteLine($"{Name} returned {book.Title}");
                    return;
                }
            }
            Console.WriteLine("Book not found in borrowed books!");
        }

        public abstract int GetMaxBorrowLimit();

        public static bool operator >(Member m1, Member m2)
        {
            return m1.BorrowIndex > m2.BorrowIndex;
        }

        public static bool operator <(Member m1, Member m2)
        {
            return m1.BorrowIndex < m2.BorrowIndex;
        }

        public static int operator +(Member m1, Member m2)
        {
            return m1.BorrowIndex + m2.BorrowIndex;
        }
    }
}