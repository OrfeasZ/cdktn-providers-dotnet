using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.IotcentralApplication
{
    [JsiiInterface(nativeType: typeof(IIotcentralApplicationIdentity), fullyQualifiedName: "azurerm.iotcentralApplication.IotcentralApplicationIdentity")]
    public interface IIotcentralApplicationIdentity
    {
        /// <summary>The type of Managed Service Identity to configure on this resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iotcentral_application#type IotcentralApplication#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        string Type
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IIotcentralApplicationIdentity), fullyQualifiedName: "azurerm.iotcentralApplication.IotcentralApplicationIdentity")]
        internal sealed class _Proxy : DeputyBase, azurerm.IotcentralApplication.IIotcentralApplicationIdentity
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The type of Managed Service Identity to configure on this resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iotcentral_application#type IotcentralApplication#type}
            /// </remarks>
            [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
            public string Type
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
