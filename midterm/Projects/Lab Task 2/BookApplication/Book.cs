using BookApplication;
using System;

namespace BookApplication
{
    class Book
    {
        private String bookName;
        private String bookAuthor;
        private String bookID;
        private String bookType;
        private int bookCopy = 5;

        public Book(String bookName, String bookAuthor, String bookID, String bookType, int bookCopy)
        {
            this.bookName = bookName;
            this.bookAuthor = bookAuthor;
            this.bookID = bookID;
            this.bookType = bookType;
            ++bookCopy;
        }

        public Book()
        {
            ++bookCopy;
        }


        public void showTotalBookInfo()
        {
            Console.WriteLine("book Name: " + this.bookName + "\n book Type: " + this.bookType
                   + "\n book Author: " + this.bookAuthor + "\n book Id: " + this.bookID + "\n Total Books: " + this.bookCopy);
            
        }    
            static void Main(string[] args)
        {
            Book B1 = new Book("OPP1", "Programming Language", "Alex", "39474h",5);
            B1.showTotalBookInfo();

        }
    }
}





