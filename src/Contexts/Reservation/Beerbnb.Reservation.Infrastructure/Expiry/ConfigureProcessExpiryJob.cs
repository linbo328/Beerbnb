using Microsoft.Extensions.Options;
using Quartz;

namespace Beerbnb.Reservation.Infrastructure.Expiry;

internal sealed class ConfigureProcessExpiryJob(IOptions<ExpiryOptions> expiryOptions)
    : IConfigureOptions<QuartzOptions>
{
    private readonly ExpiryOptions _expiryOptions = expiryOptions.Value;

    public void Configure(QuartzOptions options)
    {
        string jobName = typeof(ProcessExpiryJob).FullName!;

        options
            .AddJob<ProcessExpiryJob>(configure => configure.WithIdentity(jobName))
            .AddTrigger(configure =>
                configure
                    .ForJob(jobName)
                    .WithSimpleSchedule(schedule =>
                        schedule.WithIntervalInSeconds(_expiryOptions.IntervalInSeconds).RepeatForever()));
    }
}
