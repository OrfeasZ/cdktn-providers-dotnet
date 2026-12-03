using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.TrafficManagerProfile
{
    [JsiiInterface(nativeType: typeof(ITrafficManagerProfileDnsConfig), fullyQualifiedName: "azurerm.trafficManagerProfile.TrafficManagerProfileDnsConfig")]
    public interface ITrafficManagerProfileDnsConfig
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_profile#relative_name TrafficManagerProfile#relative_name}.</summary>
        [JsiiProperty(name: "relativeName", typeJson: "{\"primitive\":\"string\"}")]
        string RelativeName
        {
            get;
        }

        /// <summary>The TTL value of the Profile used by Local DNS resolvers and clients.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_profile#ttl TrafficManagerProfile#ttl}
        /// </remarks>
        [JsiiProperty(name: "ttl", typeJson: "{\"primitive\":\"number\"}")]
        double Ttl
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ITrafficManagerProfileDnsConfig), fullyQualifiedName: "azurerm.trafficManagerProfile.TrafficManagerProfileDnsConfig")]
        internal sealed class _Proxy : DeputyBase, azurerm.TrafficManagerProfile.ITrafficManagerProfileDnsConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_profile#relative_name TrafficManagerProfile#relative_name}.</summary>
            [JsiiProperty(name: "relativeName", typeJson: "{\"primitive\":\"string\"}")]
            public string RelativeName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The TTL value of the Profile used by Local DNS resolvers and clients.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_profile#ttl TrafficManagerProfile#ttl}
            /// </remarks>
            [JsiiProperty(name: "ttl", typeJson: "{\"primitive\":\"number\"}")]
            public double Ttl
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
