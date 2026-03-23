using System;

namespace LibrarySystem
{
    public class Library : IFineCalculator
    {
        public Book[] Books;
        public Member[] Members;
        public Transaction[] Transactions;

        private int bookCount;
        private int memberCount;
        private int transactionCount;

        public static int TotalBorrowedBooks = 0;

        public Library(int maxBooks, int maxMembers, int maxTransactions)
        {
            Books = new Book[maxBooks];
            Members = new Member[maxMembers];
            Transactions = new Transaction[maxTransactions];
            bookCount = 0;
            memberCount = 0;
            transactionCount = 0;
        }

        public void AddBook(Book book)
        {
            Books[bookCount] = book;
            bookCount++;
            Console.WriteLine($"Book '{book.Title}' added to library");
        }

        public void AddMember(Member member)
        {
            Members[memberCount] = member;
            memberCount++;
            Console.WriteLine($"Member '{member.Name}' added to library");
        }

        public void BorrowBook(int memberId, int bookId)
        {
            Member member = FindMember(memberId);
            Book book = FindBook(bookId);

            if (member == null)
            {
                Console.WriteLine("Member not found!");
                return;
            }

            if (book == null)
            {
                Console.WriteLine("Book not found!");
                return;
            }

            member.BorrowBook(book);

            if (book.IsBorrowed)
            {
                TotalBorrowedBooks++;
                Transaction t = new Transaction(transactionCount + 1, book.Title, member.Name, TransactionType.Borrow);
                Transactions[transactionCount] = t;
                transactionCount++;
            }
        }

        public void ReturnBook(int memberId, int bookId, int daysLate)
        {
            Member member = FindMember(memberId);
            Book book = FindBook(bookId);

            if (member == null)
            {
                Console.WriteLine("Member not found!");
                return;
            }

            if (book == null)
            {
                Console.WriteLine("Book not found!");
                return;
            }

            bool wasBorrowed = book.IsBorrowed;
            member.ReturnBook(book);

            if (wasBorrowed && !book.IsBorrowed)
            {
                TotalBorrowedBooks--;
                Transaction t = new Transaction(transactionCount + 1, book.Title, member.Name, TransactionType.Return);
                Transactions[transactionCount] = t;
                transactionCount++;

                if (daysLate > 0)
                {
                    double fine = CalculateFine(daysLate);
                    Console.WriteLine($"Fine for {daysLate} days late: {fine} NIS");
                }
            }
        }

        public void PrintTransactions()
        {
            Console.WriteLine("\n===== All Transactions =====");
            for (int i = 0; i < transactionCount; i++)
            {
                Transactions[i].Display();
            }
        }

        public double CalculateFine(int daysLate)
        {
            return daysLate * 2.5;
        }

        private Member FindMember(int id)
        {
            for (int i = 0; i < memberCount; i++)
            {
                if (Members[i].Id == id)
                {
                    return Members[i];
                }
            }
            return null;
        }

        private Book FindBook(int id)
        {
            for (int i = 0; i < bookCount; i++)
            {
                if (Books[i].Id == id)
                {
                    return Books[i];
                }
            }
            return null;
        }
    }
}