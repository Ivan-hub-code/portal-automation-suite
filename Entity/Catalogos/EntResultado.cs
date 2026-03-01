using System.Collections.Generic;
using System.Net;
using System.ServiceModel.Web;

namespace Entity.Catalogos
{
    public class EntResultado
    {
        public EntResultado() { }

        public EntResultado(HttpStatusCode httpStatusCode)
        {
            var webOpertationContext = WebOperationContext.Current;
            webOpertationContext.OutgoingResponse.StatusCode = httpStatusCode;
        }

        public bool exito { get; set; }
        public string error { get; set; }
        public string codeError { get; set; }
        public HttpStatusCode httpStatusCode { get; set; }
        public string codeExito { get; set; }
    }

    public class EntResultado<T> : EntResultado
    {
        public T data { get; set; }
        public List<T> datalist { get; set; }

        public List<object> objects { get; set; }
        public int value { get; set; }
        public int row { get; set; }

    }
}
