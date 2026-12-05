using Umbraco.Cms.Core.IO;
using Umbraco.Cms.Core.PropertyEditors;

namespace Limbo.Umbraco.DreamBroker.PropertyEditors;

public class DreamBrokerVideoConfigurationEditor : ConfigurationEditor<DreamBrokerVideoConfiguration> {

    public DreamBrokerVideoConfigurationEditor(IIOHelper ioHelper) : base(ioHelper) { }

}