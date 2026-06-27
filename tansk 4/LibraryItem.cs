using System;

namespace tansk_4
{
    abstract class LibraryItem
    {
        private string title;
        private string id;
        private bool isCheckedOut;
        private int yearPublished;

        public string Title
        {
            get { return title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Title cannot be empty");

                title = value;
            }
        }

        public string Id
        {
            get { return id; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Id cannot be empty");

                id = value;
            }
        }

        public bool IsCheckedOut
        {
            get { return isCheckedOut; }
            private set { isCheckedOut = value; }
        }

        public int YearPublished
        {
            get { return yearPublished; }
            set
            {
                if (value < 1450 || value > DateTime.Now.Year)
                    throw new ArgumentOutOfRangeException("Invalid year");

                yearPublished = value;
            }
        }
        public LibraryItem(string id)
        {
            Id = id;
            IsCheckedOut = false;
        }
        public virtual bool CheckOut()
        {
            if (IsCheckedOut)
                return false;

            IsCheckedOut = true;
            return true;
        }

        public virtual void ReturnItem()
        {
            IsCheckedOut = false;
        }
        public abstract string GetSummary();

        public override string ToString()
        {
            return GetSummary();
        }
    }
}