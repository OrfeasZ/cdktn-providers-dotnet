using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricCluster
{
    [JsiiInterface(nativeType: typeof(IServiceFabricClusterNodeType), fullyQualifiedName: "azurerm.serviceFabricCluster.ServiceFabricClusterNodeType")]
    public interface IServiceFabricClusterNodeType
    {
        /// <summary>The Port used for the Client Endpoint for this Node Type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#client_endpoint_port ServiceFabricCluster#client_endpoint_port}
        /// </remarks>
        [JsiiProperty(name: "clientEndpointPort", typeJson: "{\"primitive\":\"number\"}")]
        double ClientEndpointPort
        {
            get;
        }

        /// <summary>The Port used for the HTTP Endpoint for this Node Type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#http_endpoint_port ServiceFabricCluster#http_endpoint_port}
        /// </remarks>
        [JsiiProperty(name: "httpEndpointPort", typeJson: "{\"primitive\":\"number\"}")]
        double HttpEndpointPort
        {
            get;
        }

        /// <summary>The number of nodes for this Node Type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#instance_count ServiceFabricCluster#instance_count}
        /// </remarks>
        [JsiiProperty(name: "instanceCount", typeJson: "{\"primitive\":\"number\"}")]
        double InstanceCount
        {
            get;
        }

        /// <summary>Whether this is the primary node type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#is_primary ServiceFabricCluster#is_primary}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "isPrimary", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object IsPrimary
        {
            get;
        }

        /// <summary>The name of the Node Type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#name ServiceFabricCluster#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>application_ports block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#application_ports ServiceFabricCluster#application_ports}
        /// </remarks>
        [JsiiProperty(name: "applicationPorts", typeJson: "{\"fqn\":\"azurerm.serviceFabricCluster.ServiceFabricClusterNodeTypeApplicationPorts\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.ServiceFabricCluster.IServiceFabricClusterNodeTypeApplicationPorts? ApplicationPorts
        {
            get
            {
                return null;
            }
        }

        /// <summary>The capacity tags applied to the nodes in the node type, the cluster Resource Manager uses these tags to understand how much resource a node has.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#capacities ServiceFabricCluster#capacities}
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

        /// <summary>The Durability Level for this Node Type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#durability_level ServiceFabricCluster#durability_level}
        /// </remarks>
        [JsiiProperty(name: "durabilityLevel", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DurabilityLevel
        {
            get
            {
                return null;
            }
        }

        /// <summary>ephemeral_ports block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#ephemeral_ports ServiceFabricCluster#ephemeral_ports}
        /// </remarks>
        [JsiiProperty(name: "ephemeralPorts", typeJson: "{\"fqn\":\"azurerm.serviceFabricCluster.ServiceFabricClusterNodeTypeEphemeralPorts\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.ServiceFabricCluster.IServiceFabricClusterNodeTypeEphemeralPorts? EphemeralPorts
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether this node type should only run stateless services.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#is_stateless ServiceFabricCluster#is_stateless}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "isStateless", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? IsStateless
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether this node type spans across Availability Zones.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#multiple_availability_zones ServiceFabricCluster#multiple_availability_zones}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "multipleAvailabilityZones", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? MultipleAvailabilityZones
        {
            get
            {
                return null;
            }
        }

        /// <summary>The placement tags applied to nodes in the node type, which can be used to indicate where certain services (workload) should run.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#placement_properties ServiceFabricCluster#placement_properties}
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

        /// <summary>The Port used for the Reverse Proxy Endpoint for this Node Type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#reverse_proxy_endpoint_port ServiceFabricCluster#reverse_proxy_endpoint_port}
        /// </remarks>
        [JsiiProperty(name: "reverseProxyEndpointPort", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? ReverseProxyEndpointPort
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IServiceFabricClusterNodeType), fullyQualifiedName: "azurerm.serviceFabricCluster.ServiceFabricClusterNodeType")]
        internal sealed class _Proxy : DeputyBase, azurerm.ServiceFabricCluster.IServiceFabricClusterNodeType
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Port used for the Client Endpoint for this Node Type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#client_endpoint_port ServiceFabricCluster#client_endpoint_port}
            /// </remarks>
            [JsiiProperty(name: "clientEndpointPort", typeJson: "{\"primitive\":\"number\"}")]
            public double ClientEndpointPort
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The Port used for the HTTP Endpoint for this Node Type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#http_endpoint_port ServiceFabricCluster#http_endpoint_port}
            /// </remarks>
            [JsiiProperty(name: "httpEndpointPort", typeJson: "{\"primitive\":\"number\"}")]
            public double HttpEndpointPort
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The number of nodes for this Node Type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#instance_count ServiceFabricCluster#instance_count}
            /// </remarks>
            [JsiiProperty(name: "instanceCount", typeJson: "{\"primitive\":\"number\"}")]
            public double InstanceCount
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Whether this is the primary node type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#is_primary ServiceFabricCluster#is_primary}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "isPrimary", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object IsPrimary
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>The name of the Node Type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#name ServiceFabricCluster#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>application_ports block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#application_ports ServiceFabricCluster#application_ports}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "applicationPorts", typeJson: "{\"fqn\":\"azurerm.serviceFabricCluster.ServiceFabricClusterNodeTypeApplicationPorts\"}", isOptional: true)]
            public azurerm.ServiceFabricCluster.IServiceFabricClusterNodeTypeApplicationPorts? ApplicationPorts
            {
                get => GetInstanceProperty<azurerm.ServiceFabricCluster.IServiceFabricClusterNodeTypeApplicationPorts?>();
            }

            /// <summary>The capacity tags applied to the nodes in the node type, the cluster Resource Manager uses these tags to understand how much resource a node has.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#capacities ServiceFabricCluster#capacities}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "capacities", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? Capacities
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>The Durability Level for this Node Type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#durability_level ServiceFabricCluster#durability_level}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "durabilityLevel", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? DurabilityLevel
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>ephemeral_ports block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#ephemeral_ports ServiceFabricCluster#ephemeral_ports}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "ephemeralPorts", typeJson: "{\"fqn\":\"azurerm.serviceFabricCluster.ServiceFabricClusterNodeTypeEphemeralPorts\"}", isOptional: true)]
            public azurerm.ServiceFabricCluster.IServiceFabricClusterNodeTypeEphemeralPorts? EphemeralPorts
            {
                get => GetInstanceProperty<azurerm.ServiceFabricCluster.IServiceFabricClusterNodeTypeEphemeralPorts?>();
            }

            /// <summary>Whether this node type should only run stateless services.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#is_stateless ServiceFabricCluster#is_stateless}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "isStateless", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? IsStateless
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Whether this node type spans across Availability Zones.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#multiple_availability_zones ServiceFabricCluster#multiple_availability_zones}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "multipleAvailabilityZones", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? MultipleAvailabilityZones
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The placement tags applied to nodes in the node type, which can be used to indicate where certain services (workload) should run.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#placement_properties ServiceFabricCluster#placement_properties}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "placementProperties", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? PlacementProperties
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>The Port used for the Reverse Proxy Endpoint for this Node Type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#reverse_proxy_endpoint_port ServiceFabricCluster#reverse_proxy_endpoint_port}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "reverseProxyEndpointPort", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? ReverseProxyEndpointPort
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
