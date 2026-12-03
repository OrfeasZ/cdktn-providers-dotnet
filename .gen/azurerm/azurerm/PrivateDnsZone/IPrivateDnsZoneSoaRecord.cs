using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.PrivateDnsZone
{
    [JsiiInterface(nativeType: typeof(IPrivateDnsZoneSoaRecord), fullyQualifiedName: "azurerm.privateDnsZone.PrivateDnsZoneSoaRecord")]
    public interface IPrivateDnsZoneSoaRecord
    {
        /// <summary>The email contact for the SOA record.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#email PrivateDnsZone#email}
        /// </remarks>
        [JsiiProperty(name: "email", typeJson: "{\"primitive\":\"string\"}")]
        string Email
        {
            get;
        }

        /// <summary>The expire time for the SOA record.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#expire_time PrivateDnsZone#expire_time}
        /// </remarks>
        [JsiiProperty(name: "expireTime", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? ExpireTime
        {
            get
            {
                return null;
            }
        }

        /// <summary>The minimum Time To Live for the SOA record.</summary>
        /// <remarks>
        /// By convention, it is used to determine the negative caching duration.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#minimum_ttl PrivateDnsZone#minimum_ttl}
        /// </remarks>
        [JsiiProperty(name: "minimumTtl", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MinimumTtl
        {
            get
            {
                return null;
            }
        }

        /// <summary>The refresh time for the SOA record.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#refresh_time PrivateDnsZone#refresh_time}
        /// </remarks>
        [JsiiProperty(name: "refreshTime", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? RefreshTime
        {
            get
            {
                return null;
            }
        }

        /// <summary>The retry time for the SOA record.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#retry_time PrivateDnsZone#retry_time}
        /// </remarks>
        [JsiiProperty(name: "retryTime", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? RetryTime
        {
            get
            {
                return null;
            }
        }

        /// <summary>A mapping of tags which should be assigned to the resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#tags PrivateDnsZone#tags}
        /// </remarks>
        [JsiiProperty(name: "tags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? Tags
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Time To Live of the SOA Record in seconds.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#ttl PrivateDnsZone#ttl}
        /// </remarks>
        [JsiiProperty(name: "ttl", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? Ttl
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IPrivateDnsZoneSoaRecord), fullyQualifiedName: "azurerm.privateDnsZone.PrivateDnsZoneSoaRecord")]
        internal sealed class _Proxy : DeputyBase, azurerm.PrivateDnsZone.IPrivateDnsZoneSoaRecord
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The email contact for the SOA record.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#email PrivateDnsZone#email}
            /// </remarks>
            [JsiiProperty(name: "email", typeJson: "{\"primitive\":\"string\"}")]
            public string Email
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The expire time for the SOA record.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#expire_time PrivateDnsZone#expire_time}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "expireTime", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? ExpireTime
            {
                get => GetInstanceProperty<double?>();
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
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The refresh time for the SOA record.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#refresh_time PrivateDnsZone#refresh_time}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "refreshTime", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? RefreshTime
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The retry time for the SOA record.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#retry_time PrivateDnsZone#retry_time}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "retryTime", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? RetryTime
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>A mapping of tags which should be assigned to the resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#tags PrivateDnsZone#tags}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "tags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? Tags
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>The Time To Live of the SOA Record in seconds.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_dns_zone#ttl PrivateDnsZone#ttl}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "ttl", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? Ttl
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
