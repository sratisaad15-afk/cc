using System;


class DocumentNonTrouveException : Exception
{
    public DocumentNonTrouveException(string message)
        : base(message)
    {
    }
}
