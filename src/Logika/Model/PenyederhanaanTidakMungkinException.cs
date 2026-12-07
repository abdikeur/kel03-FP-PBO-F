using System;

namespace PecahanApp.Logika.Model
{
    public class PenyederhanaanTidakMungkinException : Exception
    {
        public PenyederhanaanTidakMungkinException()
            : base("Pecahan sudah dalam bentuk paling sederhana dan tidak dapat disederhanakan lagi."){}

        public PenyederhanaanTidakMungkinException(string message)
            : base(message){}

        public PenyederhanaanTidakMungkinException(string message, Exception innerException)
            : base(message, innerException){}
    }
}