using Dashboard.Entities;
namespace Dashboard.Contracts;

public record TestCaseReadDto(int Id, string Name, TestResult TestResult, DateTime CreatedAt);