using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.PrivateDnsZone
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.privateDnsZone.PrivateDnsZoneSoaRecord")]
    public class PrivateDnsZoneSoaRecord : azurerm.PrivateDnsZone.IPrivateDnsZoneSoaRecord
    {
        /// <summary>The email contact for the SOA record.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#email PrivateDnsZone#email}
        /// </remarks>
        [JsiiProperty(name: "email", typeJson: "{\"primitive\":\"string\"}")]
        public string Email
        {
            get;
            set;
        }

        /// <summary>The expire time for the SOA record.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#expire_time PrivateDnsZone#expire_time}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "expireTime", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? ExpireTime
        {
            get;
            set;
        }

        /// <summary>The minimum Time To Live for the SOA record.</summary>
        /// <remarks>
        /// By convention, it is used to determine the negative caching duration.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#minimum_ttl PrivateDnsZone#minimum_ttl}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "minimumTtl", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? MinimumTtl
        {
            get;
            set;
        }

        /// <summary>The refresh time for the SOA record.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#refresh_time PrivateDnsZone#refresh_time}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "refreshTime", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? RefreshTime
        {
            get;
            set;
        }

        /// <summary>The retry time for the SOA record.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#retry_time PrivateDnsZone#retry_time}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "retryTime", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? RetryTime
        {
            get;
            set;
        }

        /// <summary>A mapping of tags which should be assigned to the resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#tags PrivateDnsZone#tags}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        public System.Collections.Generic.IDictionary<string, string>? Tags
        {
            get;
            set;
        }

        /// <summary>The Time To Live of the SOA Record in seconds.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#ttl PrivateDnsZone#ttl}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "ttl", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? Ttl
        {
            get;
            set;
        }
    }
}
