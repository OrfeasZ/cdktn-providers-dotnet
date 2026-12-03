using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DnsCaaRecord
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.dnsCaaRecord.DnsCaaRecordRecord")]
    public class DnsCaaRecordRecord : azurerm.DnsCaaRecord.IDnsCaaRecordRecord
    {
        /// <summary>Extensible CAA flags, currently only 1 is implemented to set the issuer critical flag.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dns_caa_record#flags DnsCaaRecord#flags}
        /// </remarks>
        [JsiiProperty(name: "flags", typeJson: "{\"primitive\":\"number\"}")]
        public double Flags
        {
            get;
            set;
        }

        /// <summary>A property tag, options are `issue`, `issuewild`, `iodef`, and `contactemail`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dns_caa_record#tag DnsCaaRecord#tag}
        /// </remarks>
        [JsiiProperty(name: "tag", typeJson: "{\"primitive\":\"string\"}")]
        public string Tag
        {
            get;
            set;
        }

        /// <summary>A property value such as a registrar domain.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dns_caa_record#value DnsCaaRecord#value}
        /// </remarks>
        [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}")]
        public string Value
        {
            get;
            set;
        }
    }
}
