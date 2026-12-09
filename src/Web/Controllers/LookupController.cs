using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web.Common;

namespace Web.Controllers;

[Authorize]
public sealed class LookupController : BaseApiController
{
    private static readonly Regex MobilePattern = new(@"^09\\d{9}$", RegexOptions.Compiled);

    private readonly ApplicationDbContext _dbContext;

    public LookupController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Searches by Iranian mobile number (11 digits starting with 09)
    /// or by full name. Returns the rows produced by the matching procedure.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Find(
        [FromBody] LookupRequest request,
        CancellationToken cancellationToken)
    {
        var value = request.Value?.Trim();

        if (string.IsNullOrWhiteSpace(value))
            return BadRequest(new { message = "مقدار جستجو الزامی است." });

        var isMobile = MobilePattern.IsMatch(value);
        if (!isMobile && value.Length > 200)
            return BadRequest(new { message = "نام نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد." });

        if (isMobile && !long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out _))
            return BadRequest(new { message = "شماره موبایل معتبر نیست." });

        var connection = _dbContext.Database.GetDbConnection();
        var shouldCloseConnection = connection.State != ConnectionState.Open;

        try
        {
            if (shouldCloseConnection)
                await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = isMobile ? "[dbo].[FindMobileNumber]" : "[dbo].[FindFullName]";
            command.CommandTimeout = 30;

            var parameter = command.CreateParameter();
            parameter.ParameterName = isMobile ? "@Mobile" : "@FullName";
            if (isMobile)
            {
                parameter.DbType = DbType.Int64;
                parameter.Value = long.Parse(value!, NumberStyles.None, CultureInfo.InvariantCulture);
            }
            else
            {
                parameter.DbType = DbType.String;
                parameter.Size = 200;
                parameter.Value = value!;
            }

            command.Parameters.Add(parameter);

            var rows = new List<Dictionary<string, object?>>();
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                for (var i = 0; i < reader.FieldCount; i++)
                {
                    var columnName = reader.GetName(i);
                    if (string.IsNullOrWhiteSpace(columnName))
                        columnName = $"Column{i}";

                    // Avoid overwriting values if the procedure returns duplicate column names.
                    var key = columnName;
                    var suffix = 1;
                    while (row.ContainsKey(key))
                        key = $"{columnName}_{suffix++}";

                    row[key] = await reader.IsDBNullAsync(i, cancellationToken)
                        ? null
                        : reader.GetValue(i);
                }

                rows.Add(row);
            }

            return Ok(new
            {
                searchType = isMobile ? "mobile" : "fullName",
                procedure = isMobile ? "FindMobileNumber" : "FindFullName",
                data = rows
            });
        }
        finally
        {
            if (shouldCloseConnection && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}

public sealed class LookupRequest
{
    public string? Value { get; set; }
}
