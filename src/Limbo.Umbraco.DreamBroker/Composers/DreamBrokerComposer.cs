using Limbo.Umbraco.DreamBroker.Api;
using Limbo.Umbraco.DreamBroker.Manifests;
using Limbo.Umbraco.DreamBroker.Services;
using Microsoft.Extensions.DependencyInjection;
using Skybrud.Essentials.Umbraco.Composing;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace Limbo.Umbraco.DreamBroker.Composers;

public class DreamBrokerComposer : IComposer {

    public void Compose(IUmbracoBuilder builder) {
        builder.Services.AddSingleton<DreamBrokerService>();
        builder.AddPackageManifestReader<DreamBrokerPackageManifestReader>();
        builder.Services.ConfigureOptions<DreamBrokerSwaggerGenOptions>();
    }

}