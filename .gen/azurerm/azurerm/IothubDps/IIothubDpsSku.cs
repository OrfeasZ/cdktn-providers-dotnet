using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.IothubDps
{
    [JsiiInterface(nativeType: typeof(IIothubDpsSku), fullyQualifiedName: "azurerm.iothubDps.IothubDpsSku")]
    public interface IIothubDpsSku
    {
        /// <summary>The number of provisioned IoT Device Provisioning Service units.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iothub_dps#capacity IothubDps#capacity}
        /// </remarks>
        [JsiiProperty(name: "capacity", typeJson: "{\"primitive\":\"number\"}")]
        double Capacity
        {
            get;
        }

        /// <summary>The name of the SKU. Currently can only be set to `S1`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iothub_dps#name IothubDps#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IIothubDpsSku), fullyQualifiedName: "azurerm.iothubDps.IothubDpsSku")]
        internal sealed class _Proxy : DeputyBase, azurerm.IothubDps.IIothubDpsSku
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The number of provisioned IoT Device Provisioning Service units.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iothub_dps#capacity IothubDps#capacity}
            /// </remarks>
            [JsiiProperty(name: "capacity", typeJson: "{\"primitive\":\"number\"}")]
            public double Capacity
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The name of the SKU. Currently can only be set to `S1`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iothub_dps#name IothubDps#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
