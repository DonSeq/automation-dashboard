// Dashboard/Mapping/TestCaseMapper.cs
using Dashboard.Contracts;
using Dashboard.Entities;

namespace Dashboard.Mapping;

public static class TestCaseMapper
{
    public static TestCase ToEntity(TestCaseCreateDto dto) =>
        new() { Name = dto.Name, TestResult = dto.TestResult };

    public static TestCaseReadDto ToReadDto(TestCase entity) =>
        new(entity.Id, entity.Name, entity.TestResult, entity.CreatedAt);
}