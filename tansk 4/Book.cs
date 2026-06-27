using System;

namespace tansk_4
{
    internal class Book : LibraryItem
    {
        public Book(string id) : base(id)
        {
        }

        public string Author { get; set; }
        public string Genre { get; set; }

        private int _pageCount;

        public int PageCount
        {
            get { return _pageCount; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Page count must be greater than zero.");

                _pageCount = value;
            }
        }

        public override string GetSummary()
        {
            return $"Book: {Title}, Author: {Author}, Genre: {Genre}, Pages: {PageCount}, Year: {YearPublished}";
        }
    }
}