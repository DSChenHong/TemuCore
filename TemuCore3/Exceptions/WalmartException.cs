using System;
using System.Collections.Generic;
using System.Text;

namespace TemuCore3.Exceptions
{
    public class TemuException : Exception
    {
        public TemuException() { }
        public TemuException(string message) : base(message) { }
    }

}
