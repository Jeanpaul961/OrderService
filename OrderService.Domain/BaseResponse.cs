using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Domain;

public class BaseResponse<T>
{
    public string Message { get; set; }
    public T? Data { get; set; }
    public int ErrorCode { get; set; }

    

    public BaseResponse(string message, T? data, int errorCode = 0)
    {
        Message = message;
        Data = data;
        ErrorCode = errorCode;
    }

    public static BaseResponse<T> Success(T data, string message = "Operation successful")
        => new BaseResponse<T>(message, data, 0);

    public static BaseResponse<T> Fail(string message, int errorCode = 1)
        => new BaseResponse<T>(message, default, errorCode);
}