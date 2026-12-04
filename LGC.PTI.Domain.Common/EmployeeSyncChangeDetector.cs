using System;

namespace LGC.PTI.Common.Infrastructure.ExternalApi.Dtos;

/// <summary>
/// Compares exactly the fields that Genetec currently sends in PTI's GraphQL
/// EmployeeInput. It deliberately excludes badge/language and PTI-managed
/// fields (roles, authorizations, type, unrestrictedUsage).
/// </summary>
public static class EmployeeSyncChangeDetector
{
    /// <summary>
    /// Returns true only when the PTI record can be proven identical to the
    /// requested write. Missing PIN or unknown/deleted state must never be
    /// treated as a match. PINs are compared as strings to preserve zeroes.
    /// </summary>
    public static bool Matches(EmployeeOutDto desired, EmployeeInDto remote)
    {
        if (desired == null || remote == null || remote.Deleted != false ||
            string.IsNullOrWhiteSpace(desired.Pin) ||
            string.IsNullOrWhiteSpace(remote.Pin))
            return false;

        return string.Equals(desired.EmployeeNumber, remote.EmployeeNumber, StringComparison.Ordinal) &&
            string.Equals(desired.Pin, remote.Pin, StringComparison.Ordinal) &&
            string.Equals(desired.FirstName, remote.FirstName, StringComparison.Ordinal) &&
            string.Equals(desired.LastName, remote.LastName, StringComparison.Ordinal) &&
            string.Equals(desired.Department, remote.Department, StringComparison.Ordinal) &&
            desired.Active == remote.Active;
    }
}
