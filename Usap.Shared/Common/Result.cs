using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace UsapV2.Shared.Common
{
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public T? Value { get; }
        public int StatusCode { get; set; }


       public Result(bool IsSuccess , T? Value, int StatusCode)
        {
            this.IsSuccess = IsSuccess;
            this.Value = Value;
            this.StatusCode = StatusCode;
        }
        public static Result<T> Success(T value) => new(true, value, 200);
        public static Result<T> NotFound() => new(false, default, 404);
        public static Result<T> Unauthorized() => new(false, default, 401);
        public static Result<T> Conflict() => new(false, default, 409);
        public static Result<T> Forbidden() => new(false, default, 403);
        public static Result<T> NoContent() => new(true, default, 204);
        public static Result<T> InternalServerError() => new(false, default, 500);

    }
}
