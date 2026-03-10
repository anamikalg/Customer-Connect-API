
namespace LG_CustomerUtility.Utility
{
    /// <summary>
    /// status code within all applicaiton
    /// </summary>
    class HttpStatusCode
    {
    }

    public enum Acceptable
    {
        // OK = 200, we are not going to use 200 anywhere in the code. 
        //200 is default status code fired by the API
        Created = 201,
        Accepted = 202,
        Found = 302
    }

    public enum NotAcceptable
    {
        BadRequest = 400,
        Unauthorized = 401,
        Forbidden = 403,
        NotFound = 404,
        MethodNotAllowed = 405,
        NotAcceptable = 406,
        NotModified = 304
    }
}
