namespace CleanArchitectureTemplate.Application.Common.Models;

/// <summary>
/// Standard response wrapper สำหรับผลลัพธ์ของ Command/Query
/// </summary>
public class Result
{
    public bool Succeeded { get; init; }
    public string[] Errors { get; init; } = Array.Empty<string>();

    public static Result Success() => new() { Succeeded = true };

    public static Result Failure(IEnumerable<string> errors) =>
        new() { Succeeded = false, Errors = errors.ToArray() };

    public static Result Failure(string error) => Failure(new[] { error });
}

/// <summary>
/// Result ที่มี payload ส่งกลับด้วย
/// </summary>
public class Result<T> : Result
{
    public T? Data { get; init; }

    public static Result<T> Success(T data) => new() { Succeeded = true, Data = data };

    public static new Result<T> Failure(IEnumerable<string> errors) =>
        new() { Succeeded = false, Errors = errors.ToArray() };

    public static new Result<T> Failure(string error) => Failure(new[] { error });
}
