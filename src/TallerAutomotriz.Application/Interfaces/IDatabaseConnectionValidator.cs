using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Interfaces;

public interface IDatabaseConnectionValidator
{
    ValidationResult Validate(DatabaseConnectionRequest request);
}