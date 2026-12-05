using System.Collections.Generic;
using System.Threading.Tasks;
using Limbo.Umbraco.DreamBroker.PropertyEditors;
using Skybrud.Essentials.Umbraco.Constants;
using Skybrud.Essentials.Umbraco.Manifests.Extensions;
using Skybrud.Essentials.Umbraco.Manifests.Extensions.Icons;
using Skybrud.Essentials.Umbraco.Manifests.Extensions.Localization;
using Skybrud.Essentials.Umbraco.Manifests.Extensions.Modals;
using Skybrud.Essentials.Umbraco.Manifests.Extensions.PropertyEditors;
using Umbraco.Cms.Core.Manifest;
using Umbraco.Cms.Infrastructure.Manifest;

using static Limbo.Umbraco.DreamBroker.DreamBrokerPackage;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Limbo.Umbraco.DreamBroker.Manifests;

public class DreamBrokerPackageManifestReader : IPackageManifestReader {

    public async Task<IEnumerable<PackageManifest>> ReadPackageManifestsAsync() {

        List<PackageManifest> manifests = [
            new() {
                Id = Alias,
                Name = Name,
                AllowTelemetry = true,
                Version = InformationalVersion,
                Extensions = [..GetExtensions()],
                Importmap = new PackageManifestImportmap {
                    Imports = new Dictionary<string, string> {
                        { "@limbo/dreambroker/service", $"/App_Plugins/{Alias}/Service.js" },
                        { "@limbo/dreambroker/modals/tokens", $"/App_Plugins/{Alias}/Modals/Tokens.js" },
                        { "@limbo/dreambroker/modals/select-video", $"/App_Plugins/{Alias}/Modals/SelectVideo.js" },
                        { "@limbo/dreambroker/modals/suggest-channel", $"/App_Plugins/{Alias}/Modals/SuggestChannel.js" }
                    }
                }
            }
        ];

        return await Task.FromResult(manifests);

    }

    private static IEnumerable<IExtension> GetExtensions() {

        yield return new IconsExtension {
            Alias = $"{Alias}.Icons",
            Name = $"{Name}: Icons",
            Js = $"/App_Plugins/{Alias}/Icons.js"
        };

        yield return new LocalizationExtension {
            Alias = $"{Alias}.Localization.EnUs",
            Name = $"{Name}: English (en-US)",
            Js = $"/App_Plugins/{Alias}/Localization/en-US.js",
            Meta = new LocalizationMeta { Culture = "en" }
        };

        yield return new LocalizationExtension {
            Alias = $"{Alias}.Localization.DaDk",
            Name = $"{Name}: Danish (da-DK)",
            Js = $"/App_Plugins/{Alias}/Localization/da-DK.js",
            Meta = new LocalizationMeta { Culture = "da" }
        };

        yield return new PropertyEditorSchemaExtension {
            Alias = DreamBrokerVideoPropertyEditor.EditorAlias,
            Name = $"{Name}: Video Property Editor Schema",
            Meta = new PropertyEditorSchemaMeta {
                DefaultPropertyEditorUiAlias = DreamBrokerVideoPropertyEditor.EditorUiAlias,
                Settings = new PropertyEditorSettings {
                    Properties = [
                        new PropertyEditorSettingsProperty {
                            Alias = "hideLabel",
                            Label = "Hide label?",
                            Description = "Should the label in the property editor be hidden?",
                            PropertyEditorUiAlias = UmbracoPropertyEditorUiAliases.Toggle
                        }
                    ]
                }
            }
        };

        yield return new PropertyEditorUiExtension {
            Alias = DreamBrokerVideoPropertyEditor.EditorUiAlias,
            Name = $"{Name}: Video Property Editor UI",
            Js = $"/App_Plugins/{Alias}/Elements/Video.js",
            Meta = new PropertyEditorUiMeta {
                Label = "Limbo DreamBroker Video",
                PropertyEditorSchemaAlias = DreamBrokerVideoPropertyEditor.EditorAlias,
                Icon = "limbo-dreambroker-alt",
                Group = "Limbo",
                SupportsReadOnly = true
            }
        };

        yield return new ModalExtension {
            Alias = $"{Alias}.SelectVideoModal",
            Name = $"{Name}: Select Video Modal",
            Element = $"/App_Plugins/{Alias}/Modals/SelectVideo.js"
        };

        yield return new ModalExtension {
            Alias = $"{Alias}.SuggestChannelModal",
            Name = $"{Name}: Suggest Channel Modal",
            Element = $"/App_Plugins/{Alias}/Modals/SuggestChannel.js"
        };

    }

}
