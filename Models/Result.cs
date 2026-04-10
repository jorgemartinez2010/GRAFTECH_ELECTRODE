using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GRAFTECH.Models
{
    public class Result<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public Result()
        {
        }
        private Result(bool isSuccess, string error, T data)
        {
            IsSuccess = isSuccess;
            Message = error;
            Data = data;
        }
        public static Result<T> Success(T data, string messageresult = "")
        {
            return new Result<T>(true, messageresult, data);
        }
        public static Result<T> Success(string messageresult = "")
        {
            return new Result<T>(true, messageresult, default(T));
        }
        public static Result<T> Failure(string error)
        {
            return new Result<T>(false, error, default(T));
        }
    }
}