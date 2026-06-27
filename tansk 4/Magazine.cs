using System;
using System.Collections.Generic;
using System.Text;

namespace tansk_4
{
    internal class Magazine : LibraryItem
    {
        public Magazine(string id) : base(id)
        {
        }

        public override string GetSummary()
        {
            throw new NotImplementedException();
        }

        public int IssueNumber { get; set; }
        public int Publisher { get; set; }


       




    }
}
