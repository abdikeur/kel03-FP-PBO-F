using System;

namespace PecahanApp.Logika.Model
{
    public class PotonganBelumSamaException : Exception
    {
        public PotonganBelumSamaException()
            : base("Ukuran potongan Batang A dan Batang B belum sama."){}

        public PotonganBelumSamaException(string message)
            : base(message){}

        public PotonganBelumSamaException(string message, Exception innerException)
            : base(message, innerException){}
    }
}