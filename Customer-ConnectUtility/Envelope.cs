
namespace LG_CustomerUtility
{

    /// <summary>
    /// Envelop Class Wrapper Class for OutGoing/InComing Message
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class Envelope<T>
    {
        public T Data { get; set; }

        public string Message { get; set; }

        public int MessageCode { get; set; }
    }
}
