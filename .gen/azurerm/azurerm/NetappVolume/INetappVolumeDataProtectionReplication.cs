using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NetappVolume
{
    [JsiiInterface(nativeType: typeof(INetappVolumeDataProtectionReplication), fullyQualifiedName: "azurerm.netappVolume.NetappVolumeDataProtectionReplication")]
    public interface INetappVolumeDataProtectionReplication
    {
        /// <summary>The Azure Region in which to provision the resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume#remote_volume_location NetappVolume#remote_volume_location}
        /// </remarks>
        [JsiiProperty(name: "remoteVolumeLocation", typeJson: "{\"primitive\":\"string\"}")]
        string RemoteVolumeLocation
        {
            get;
        }

        /// <summary>Resource ID of the primary volume.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume#remote_volume_resource_id NetappVolume#remote_volume_resource_id}
        /// </remarks>
        [JsiiProperty(name: "remoteVolumeResourceId", typeJson: "{\"primitive\":\"string\"}")]
        string RemoteVolumeResourceId
        {
            get;
        }

        /// <summary>Replication frequency.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume#replication_frequency NetappVolume#replication_frequency}
        /// </remarks>
        [JsiiProperty(name: "replicationFrequency", typeJson: "{\"primitive\":\"string\"}")]
        string ReplicationFrequency
        {
            get;
        }

        /// <summary>The endpoint type, default value is `dst` for destination.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume#endpoint_type NetappVolume#endpoint_type}
        /// </remarks>
        [JsiiProperty(name: "endpointType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? EndpointType
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(INetappVolumeDataProtectionReplication), fullyQualifiedName: "azurerm.netappVolume.NetappVolumeDataProtectionReplication")]
        internal sealed class _Proxy : DeputyBase, azurerm.NetappVolume.INetappVolumeDataProtectionReplication
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Azure Region in which to provision the resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume#remote_volume_location NetappVolume#remote_volume_location}
            /// </remarks>
            [JsiiProperty(name: "remoteVolumeLocation", typeJson: "{\"primitive\":\"string\"}")]
            public string RemoteVolumeLocation
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Resource ID of the primary volume.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume#remote_volume_resource_id NetappVolume#remote_volume_resource_id}
            /// </remarks>
            [JsiiProperty(name: "remoteVolumeResourceId", typeJson: "{\"primitive\":\"string\"}")]
            public string RemoteVolumeResourceId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Replication frequency.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume#replication_frequency NetappVolume#replication_frequency}
            /// </remarks>
            [JsiiProperty(name: "replicationFrequency", typeJson: "{\"primitive\":\"string\"}")]
            public string ReplicationFrequency
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The endpoint type, default value is `dst` for destination.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume#endpoint_type NetappVolume#endpoint_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "endpointType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? EndpointType
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
