using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DnsMxRecord
{
    [JsiiInterface(nativeType: typeof(IDnsMxRecordRecord), fullyQualifiedName: "azurerm.dnsMxRecord.DnsMxRecordRecord")]
    public interface IDnsMxRecordRecord
    {
        /// <summary>The mail server responsible for the domain covered by the MX record.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dns_mx_record#exchange DnsMxRecord#exchange}
        /// </remarks>
        [JsiiProperty(name: "exchange", typeJson: "{\"primitive\":\"string\"}")]
        string Exchange
        {
            get;
        }

        /// <summary>String representing the `preference` value of the MX records. Records with lower preference value take priority.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dns_mx_record#preference DnsMxRecord#preference}
        /// </remarks>
        [JsiiProperty(name: "preference", typeJson: "{\"primitive\":\"string\"}")]
        string Preference
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IDnsMxRecordRecord), fullyQualifiedName: "azurerm.dnsMxRecord.DnsMxRecordRecord")]
        internal sealed class _Proxy : DeputyBase, azurerm.DnsMxRecord.IDnsMxRecordRecord
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The mail server responsible for the domain covered by the MX record.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dns_mx_record#exchange DnsMxRecord#exchange}
            /// </remarks>
            [JsiiProperty(name: "exchange", typeJson: "{\"primitive\":\"string\"}")]
            public string Exchange
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>String representing the `preference` value of the MX records. Records with lower preference value take priority.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dns_mx_record#preference DnsMxRecord#preference}
            /// </remarks>
            [JsiiProperty(name: "preference", typeJson: "{\"primitive\":\"string\"}")]
            public string Preference
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
