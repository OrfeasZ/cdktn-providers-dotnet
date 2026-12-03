using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.PrivateDnsMxRecord
{
    [JsiiInterface(nativeType: typeof(IPrivateDnsMxRecordRecord), fullyQualifiedName: "azurerm.privateDnsMxRecord.PrivateDnsMxRecordRecord")]
    public interface IPrivateDnsMxRecordRecord
    {
        /// <summary>The FQDN of the exchange the MX record points to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_mx_record#exchange PrivateDnsMxRecord#exchange}
        /// </remarks>
        [JsiiProperty(name: "exchange", typeJson: "{\"primitive\":\"string\"}")]
        string Exchange
        {
            get;
        }

        /// <summary>The preference of the MX record.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_mx_record#preference PrivateDnsMxRecord#preference}
        /// </remarks>
        [JsiiProperty(name: "preference", typeJson: "{\"primitive\":\"number\"}")]
        double Preference
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IPrivateDnsMxRecordRecord), fullyQualifiedName: "azurerm.privateDnsMxRecord.PrivateDnsMxRecordRecord")]
        internal sealed class _Proxy : DeputyBase, azurerm.PrivateDnsMxRecord.IPrivateDnsMxRecordRecord
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The FQDN of the exchange the MX record points to.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_mx_record#exchange PrivateDnsMxRecord#exchange}
            /// </remarks>
            [JsiiProperty(name: "exchange", typeJson: "{\"primitive\":\"string\"}")]
            public string Exchange
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The preference of the MX record.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_mx_record#preference PrivateDnsMxRecord#preference}
            /// </remarks>
            [JsiiProperty(name: "preference", typeJson: "{\"primitive\":\"number\"}")]
            public double Preference
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
