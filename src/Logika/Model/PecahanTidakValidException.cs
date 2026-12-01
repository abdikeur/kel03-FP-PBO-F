using System;

namespace PecahanApp.Logika.Model
{
    public class PecahanTidakValidException : Exception
    {
        public PecahanTidakValidException()
            : base("Pecahan tidak valid."){}

        public PecahanTidakValidException(string message)
            : base(message){}

        public PecahanTidakValidException(string message, Exception innerException)
            : base(message, innerException){}
    }
}