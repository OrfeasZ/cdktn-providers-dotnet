using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricManagedCluster
{
    [JsiiInterface(nativeType: typeof(IServiceFabricManagedClusterNodeType), fullyQualifiedName: "azurerm.serviceFabricManagedCluster.ServiceFabricManagedClusterNodeType")]
    public interface IServiceFabricManagedClusterNodeType
    {
        /// <summary>Sets the port range available for applications. Format is `&lt;from_port&gt;-&lt;to_port&gt;`, for example `10000-20000`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#application_port_range ServiceFabricManagedCluster#application_port_range}
        /// </remarks>
        [JsiiProperty(name: "applicationPortRange", typeJson: "{\"primitive\":\"string\"}")]
        string ApplicationPortRange
        {
            get;
        }

        /// <summary>The size of the data disk in gigabytes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#data_disk_size_gb ServiceFabricManagedCluster#data_disk_size_gb}
        /// </remarks>
        [JsiiProperty(name: "dataDiskSizeGb", typeJson: "{\"primitive\":\"number\"}")]
        double DataDiskSizeGb
        {
            get;
        }

        /// <summary>Sets the port range available for the OS.</summary>
        /// <remarks>
        /// Format is <c>&lt;from_port&gt;-&lt;to_port&gt;</c>, for example <c>10000-20000</c>. There has to be at least 255 ports available and cannot overlap with <c>application_port_range</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#ephemeral_port_range ServiceFabricManagedCluster#ephemeral_port_range}
        /// </remarks>
        [JsiiProperty(name: "ephemeralPortRange", typeJson: "{\"primitive\":\"string\"}")]
        string EphemeralPortRange
        {
            get;
        }

        /// <summary>The name which should be used for this node type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#name ServiceFabricManagedCluster#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The offer type of the marketplace image cluster VMs will use.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#vm_image_offer ServiceFabricManagedCluster#vm_image_offer}
        /// </remarks>
        [JsiiProperty(name: "vmImageOffer", typeJson: "{\"primitive\":\"string\"}")]
        string VmImageOffer
        {
            get;
        }

        /// <summary>The publisher of the marketplace image cluster VMs will use.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#vm_image_publisher ServiceFabricManagedCluster#vm_image_publisher}
        /// </remarks>
        [JsiiProperty(name: "vmImagePublisher", typeJson: "{\"primitive\":\"string\"}")]
        string VmImagePublisher
        {
            get;
        }

        /// <summary>The SKU of the marketplace image cluster VMs will use.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#vm_image_sku ServiceFabricManagedCluster#vm_image_sku}
        /// </remarks>
        [JsiiProperty(name: "vmImageSku", typeJson: "{\"primitive\":\"string\"}")]
        string VmImageSku
        {
            get;
        }

        /// <summary>The version of the marketplace image cluster VMs will use.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#vm_image_version ServiceFabricManagedCluster#vm_image_version}
        /// </remarks>
        [JsiiProperty(name: "vmImageVersion", typeJson: "{\"primitive\":\"string\"}")]
        string VmImageVersion
        {
            get;
        }

        /// <summary>The number of instances this node type will launch.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#vm_instance_count ServiceFabricManagedCluster#vm_instance_count}
        /// </remarks>
        [JsiiProperty(name: "vmInstanceCount", typeJson: "{\"primitive\":\"number\"}")]
        double VmInstanceCount
        {
            get;
        }

        /// <summary>The size of the instances in this node type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#vm_size ServiceFabricManagedCluster#vm_size}
        /// </remarks>
        [JsiiProperty(name: "vmSize", typeJson: "{\"primitive\":\"string\"}")]
        string VmSize
        {
            get;
        }

        /// <summary>A list of key/value pairs used to set capacity tags for this node type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#capacities ServiceFabricManagedCluster#capacities}
        /// </remarks>
        [JsiiProperty(name: "capacities", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? Capacities
        {
            get
            {
                return null;
            }
        }

        /// <summary>The type of the disk to use for storing data.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#data_disk_type ServiceFabricManagedCluster#data_disk_type}
        /// </remarks>
        [JsiiProperty(name: "dataDiskType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DataDiskType
        {
            get
            {
                return null;
            }
        }

        /// <summary>If set the node type can be composed of multiple placement groups.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#multiple_placement_groups_enabled ServiceFabricManagedCluster#multiple_placement_groups_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "multiplePlacementGroupsEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? MultiplePlacementGroupsEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>A list of placement tags that can be used to indicate where services should run.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#placement_properties ServiceFabricManagedCluster#placement_properties}
        /// </remarks>
        [JsiiProperty(name: "placementProperties", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? PlacementProperties
        {
            get
            {
                return null;
            }
        }

        /// <summary>If set to true, system services will run on this node type.</summary>
        /// <remarks>
        /// Only one node type should be marked as primary. Primary node type cannot be deleted or changed once they're created.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#primary ServiceFabricManagedCluster#primary}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "primary", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Primary
        {
            get
            {
                return null;
            }
        }

        /// <summary>If set to true, only stateless workloads can run on this node type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#stateless ServiceFabricManagedCluster#stateless}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "stateless", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Stateless
        {
            get
            {
                return null;
            }
        }

        /// <summary>vm_secrets block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#vm_secrets ServiceFabricManagedCluster#vm_secrets}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.ServiceFabricManagedCluster.IServiceFabricManagedClusterNodeTypeVmSecrets" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "vmSecrets", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.serviceFabricManagedCluster.ServiceFabricManagedClusterNodeTypeVmSecrets\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? VmSecrets
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IServiceFabricManagedClusterNodeType), fullyQualifiedName: "azurerm.serviceFabricManagedCluster.ServiceFabricManagedClusterNodeType")]
        internal sealed class _Proxy : DeputyBase, azurerm.ServiceFabricManagedCluster.IServiceFabricManagedClusterNodeType
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Sets the port range available for applications. Format is `&lt;from_port&gt;-&lt;to_port&gt;`, for example `10000-20000`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#application_port_range ServiceFabricManagedCluster#application_port_range}
            /// </remarks>
            [JsiiProperty(name: "applicationPortRange", typeJson: "{\"primitive\":\"string\"}")]
            public string ApplicationPortRange
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The size of the data disk in gigabytes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#data_disk_size_gb ServiceFabricManagedCluster#data_disk_size_gb}
            /// </remarks>
            [JsiiProperty(name: "dataDiskSizeGb", typeJson: "{\"primitive\":\"number\"}")]
            public double DataDiskSizeGb
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Sets the port range available for the OS.</summary>
            /// <remarks>
            /// Format is <c>&lt;from_port&gt;-&lt;to_port&gt;</c>, for example <c>10000-20000</c>. There has to be at least 255 ports available and cannot overlap with <c>application_port_range</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#ephemeral_port_range ServiceFabricManagedCluster#ephemeral_port_range}
            /// </remarks>
            [JsiiProperty(name: "ephemeralPortRange", typeJson: "{\"primitive\":\"string\"}")]
            public string EphemeralPortRange
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name which should be used for this node type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#name ServiceFabricManagedCluster#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The offer type of the marketplace image cluster VMs will use.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#vm_image_offer ServiceFabricManagedCluster#vm_image_offer}
            /// </remarks>
            [JsiiProperty(name: "vmImageOffer", typeJson: "{\"primitive\":\"string\"}")]
            public string VmImageOffer
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The publisher of the marketplace image cluster VMs will use.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#vm_image_publisher ServiceFabricManagedCluster#vm_image_publisher}
            /// </remarks>
            [JsiiProperty(name: "vmImagePublisher", typeJson: "{\"primitive\":\"string\"}")]
            public string VmImagePublisher
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The SKU of the marketplace image cluster VMs will use.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#vm_image_sku ServiceFabricManagedCluster#vm_image_sku}
            /// </remarks>
            [JsiiProperty(name: "vmImageSku", typeJson: "{\"primitive\":\"string\"}")]
            public string VmImageSku
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The version of the marketplace image cluster VMs will use.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#vm_image_version ServiceFabricManagedCluster#vm_image_version}
            /// </remarks>
            [JsiiProperty(name: "vmImageVersion", typeJson: "{\"primitive\":\"string\"}")]
            public string VmImageVersion
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The number of instances this node type will launch.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#vm_instance_count ServiceFabricManagedCluster#vm_instance_count}
            /// </remarks>
            [JsiiProperty(name: "vmInstanceCount", typeJson: "{\"primitive\":\"number\"}")]
            public double VmInstanceCount
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The size of the instances in this node type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#vm_size ServiceFabricManagedCluster#vm_size}
            /// </remarks>
            [JsiiProperty(name: "vmSize", typeJson: "{\"primitive\":\"string\"}")]
            public string VmSize
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A list of key/value pairs used to set capacity tags for this node type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#capacities ServiceFabricManagedCluster#capacities}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "capacities", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? Capacities
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>The type of the disk to use for storing data.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#data_disk_type ServiceFabricManagedCluster#data_disk_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "dataDiskType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? DataDiskType
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>If set the node type can be composed of multiple placement groups.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#multiple_placement_groups_enabled ServiceFabricManagedCluster#multiple_placement_groups_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "multiplePlacementGroupsEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? MultiplePlacementGroupsEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>A list of placement tags that can be used to indicate where services should run.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#placement_properties ServiceFabricManagedCluster#placement_properties}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "placementProperties", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? PlacementProperties
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>If set to true, system services will run on this node type.</summary>
            /// <remarks>
            /// Only one node type should be marked as primary. Primary node type cannot be deleted or changed once they're created.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#primary ServiceFabricManagedCluster#primary}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "primary", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? Primary
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>If set to true, only stateless workloads can run on this node type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#stateless ServiceFabricManagedCluster#stateless}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "stateless", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? Stateless
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>vm_secrets block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#vm_secrets ServiceFabricManagedCluster#vm_secrets}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.ServiceFabricManagedCluster.IServiceFabricManagedClusterNodeTypeVmSecrets" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "vmSecrets", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.serviceFabricManagedCluster.ServiceFabricManagedClusterNodeTypeVmSecrets\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? VmSecrets
            {
                get => GetInstanceProperty<object?>();
            }
        }
    }
}
