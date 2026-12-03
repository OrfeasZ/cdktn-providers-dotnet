using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchAccount
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.batchAccount.BatchAccountNetworkProfileNodeManagementAccessIpRule")]
    public class BatchAccountNetworkProfileNodeManagementAccessIpRule : azurerm.BatchAccount.IBatchAccountNetworkProfileNodeManagementAccessIpRule
    {
        /// <summary>The CIDR block from which requests will match the rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_account#ip_range BatchAccount#ip_range}
        /// </remarks>
        [JsiiProperty(name: "ipRange", typeJson: "{\"primitive\":\"string\"}")]
        public string IpRange
        {
            get;
            set;
        }

        /// <summary>The action of the IP rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_account#action BatchAccount#action}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "action", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Action
        {
            get;
            set;
        }
    }
}
