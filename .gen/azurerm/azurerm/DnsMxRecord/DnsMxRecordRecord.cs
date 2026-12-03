using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DnsMxRecord
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.dnsMxRecord.DnsMxRecordRecord")]
    public class DnsMxRecordRecord : azurerm.DnsMxRecord.IDnsMxRecordRecord
    {
        /// <summary>The mail server responsible for the domain covered by the MX record.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dns_mx_record#exchange DnsMxRecord#exchange}
        /// </remarks>
        [JsiiProperty(name: "exchange", typeJson: "{\"primitive\":\"string\"}")]
        public string Exchange
        {
            get;
            set;
        }

        /// <summary>String representing the `preference` value of the MX records. Records with lower preference value take priority.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dns_mx_record#preference DnsMxRecord#preference}
        /// </remarks>
        [JsiiProperty(name: "preference", typeJson: "{\"primitive\":\"string\"}")]
        public string Preference
        {
            get;
            set;
        }
    }
}
