namespace Astera.Api.Extensions;

public static class OptionExtensions
{
    public static T AddOptions<T>(this WebApplicationBuilder builder, string sectionName) where T : class
    {
        builder.Services
            .AddOptions<T>()
            .BindConfiguration(sectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return builder.Configuration.GetRequiredSection(sectionName).Get<T>()!;
    }

    public static T GetOption<T>(this WebApplicationBuilder builder, string sectionName) where T : class
    {
        return builder.Configuration.GetRequiredSection(sectionName).Get<T>()!;
    }
}
