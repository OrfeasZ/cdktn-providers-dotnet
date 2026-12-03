using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DnsCaaRecord
{
    [JsiiInterface(nativeType: typeof(IDnsCaaRecordRecord), fullyQualifiedName: "azurerm.dnsCaaRecord.DnsCaaRecordRecord")]
    public interface IDnsCaaRecordRecord
    {
        /// <summary>Extensible CAA flags, currently only 1 is implemented to set the issuer critical flag.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dns_caa_record#flags DnsCaaRecord#flags}
        /// </remarks>
        [JsiiProperty(name: "flags", typeJson: "{\"primitive\":\"number\"}")]
        double Flags
        {
            get;
        }

        /// <summary>A property tag, options are `issue`, `issuewild`, `iodef`, and `contactemail`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dns_caa_record#tag DnsCaaRecord#tag}
        /// </remarks>
        [JsiiProperty(name: "tag", typeJson: "{\"primitive\":\"string\"}")]
        string Tag
        {
            get;
        }

        /// <summary>A property value such as a registrar domain.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dns_caa_record#value DnsCaaRecord#value}
        /// </remarks>
        [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}")]
        string Value
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IDnsCaaRecordRecord), fullyQualifiedName: "azurerm.dnsCaaRecord.DnsCaaRecordRecord")]
        internal sealed class _Proxy : DeputyBase, azurerm.DnsCaaRecord.IDnsCaaRecordRecord
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Extensible CAA flags, currently only 1 is implemented to set the issuer critical flag.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dns_caa_record#flags DnsCaaRecord#flags}
            /// </remarks>
            [JsiiProperty(name: "flags", typeJson: "{\"primitive\":\"number\"}")]
            public double Flags
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>A property tag, options are `issue`, `issuewild`, `iodef`, and `contactemail`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dns_caa_record#tag DnsCaaRecord#tag}
            /// </remarks>
            [JsiiProperty(name: "tag", typeJson: "{\"primitive\":\"string\"}")]
            public string Tag
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A property value such as a registrar domain.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dns_caa_record#value DnsCaaRecord#value}
            /// </remarks>
            [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}")]
            public string Value
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
