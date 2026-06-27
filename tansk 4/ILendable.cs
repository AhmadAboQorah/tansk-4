using System;
using System.Collections.Generic;
using System.Text;

namespace tansk_4
{
    public interface ILendable
    {


        public int MaxLoanDays { get; set; }
        public int DueDate { get; set; }
    }
}
