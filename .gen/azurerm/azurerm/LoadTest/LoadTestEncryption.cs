using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.LoadTest
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.loadTest.LoadTestEncryption")]
    public class LoadTestEncryption : azurerm.LoadTest.ILoadTestEncryption
    {
        /// <summary>identity block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/load_test#identity LoadTest#identity}
        /// </remarks>
        [JsiiProperty(name: "identity", typeJson: "{\"fqn\":\"azurerm.loadTest.LoadTestEncryptionIdentity\"}")]
        public azurerm.LoadTest.ILoadTestEncryptionIdentity Identity
        {
            get;
            set;
        }

        /// <summary>The URI specifying the Key Vault and key to be used to encrypt data in this resource.</summary>
        /// <remarks>
        /// The URI should include the key version.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/load_test#key_url LoadTest#key_url}
        /// </remarks>
        [JsiiProperty(name: "keyUrl", typeJson: "{\"primitive\":\"string\"}")]
        public string KeyUrl
        {
            get;
            set;
        }
    }
}
