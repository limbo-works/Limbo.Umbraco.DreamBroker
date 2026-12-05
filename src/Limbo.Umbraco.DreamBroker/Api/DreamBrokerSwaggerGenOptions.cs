using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Limbo.Umbraco.DreamBroker.Api;

public class DreamBrokerSwaggerGenOptions : IConfigureOptions<SwaggerGenOptions> {

    public void Configure(SwaggerGenOptions options) {
        options.SwaggerDoc(DreamBrokerApiConstants.Alias, new OpenApiInfo {
            Title = DreamBrokerApiConstants.Name,
            Version = DreamBrokerApiConstants.Version
        });
        options.OperationFilter<DreamBrokerSecurityFilter>();
    }

}