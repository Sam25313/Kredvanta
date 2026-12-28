using System.Globalization;
using Kredvanta.Data;
using Kredvanta.Models.System;
using Microsoft.EntityFrameworkCore;

namespace Kredvanta.Services.Payments;

public static class BusinessFundingPricing
{
    public const string SettingKey = "FinancialStatements.GenerationFee";
    public const decimal DefaultFee = 50m;

    public static async Task<decimal> GetFeeAsync(ApplicationDbContext db, IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        var configuredValue = await db.ApplicationSettings.AsNoTracking()
            .Where(setting => setting.Key == SettingKey)
            .Select(setting => setting.Value)
            .FirstOrDefaultAsync(cancellationToken);

        if (decimal.TryParse(configuredValue, NumberStyles.Number, CultureInfo.InvariantCulture, out var storedFee) &&
            storedFee > 0 && storedFee == decimal.Truncate(storedFee))
            return storedFee;

        var configFee = configuration.GetValue<decimal?>("FinancialStatements:GenerationFee");
        return configFee is > 0 && configFee == decimal.Truncate(configFee.Value) ? configFee.Value : DefaultFee;
    }

    public static async Task SetFeeAsync(ApplicationDbContext db, decimal fee, CancellationToken cancellationToken = default)
    {
        var setting = await db.ApplicationSettings.FirstOrDefaultAsync(item => item.Key == SettingKey, cancellationToken);
        if (setting is null)
        {
            db.ApplicationSettings.Add(new ApplicationSetting
            {
                Key = SettingKey,
                Value = fee.ToString(CultureInfo.InvariantCulture)
            });
        }
        else
        {
            setting.Value = fee.ToString(CultureInfo.InvariantCulture);
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
