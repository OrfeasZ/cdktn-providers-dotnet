using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.TrafficManagerProfile
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.trafficManagerProfile.TrafficManagerProfileDnsConfig")]
    public class TrafficManagerProfileDnsConfig : azurerm.TrafficManagerProfile.ITrafficManagerProfileDnsConfig
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_profile#relative_name TrafficManagerProfile#relative_name}.</summary>
        [JsiiProperty(name: "relativeName", typeJson: "{\"primitive\":\"string\"}")]
        public string RelativeName
        {
            get;
            set;
        }

        /// <summary>The TTL value of the Profile used by Local DNS resolvers and clients.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_profile#ttl TrafficManagerProfile#ttl}
        /// </remarks>
        [JsiiProperty(name: "ttl", typeJson: "{\"primitive\":\"number\"}")]
        public double Ttl
        {
            get;
            set;
        }
    }
}
