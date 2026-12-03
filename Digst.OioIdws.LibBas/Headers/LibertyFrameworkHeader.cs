using System.Net.Security;
using System.ServiceModel.Channels;
using System.Xml;

namespace Digst.OioIdws.LibBas.Headers
{
    /// <summary>
    /// A class that represents the liberty framework message header.
    /// </summary>
    [System.Serializable]
    public class LibertyFrameworkHeader : MessageHeader
    {
        public LibertyFrameworkHeader()
        {
            Name = Common.Constants.LibBas.HeaderName;
            Namespace = Common.Constants.LibBas.HeaderNameSpace;
        }

        public override bool MustUnderstand { get; }

        public override string Name { get; }

        public override string Namespace { get; }

        protected override void OnWriteHeaderContents(XmlDictionaryWriter writer, MessageVersion messageVersion)
        {
            writer.WriteAttributeString(Common.Constants.LibBas.ProfileName, Common.Constants.LibBas.ProfileNameSpace, Common.Constants.LibBas.ProfileValue);
            writer.WriteAttributeString(Common.Constants.LibBas.VersionName, Common.Constants.LibBas.VersionValue);
        }
    }
}
