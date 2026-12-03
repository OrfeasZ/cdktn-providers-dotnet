using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricManagedCluster
{
    [JsiiInterface(nativeType: typeof(IServiceFabricManagedClusterLbRule), fullyQualifiedName: "azurerm.serviceFabricManagedCluster.ServiceFabricManagedClusterLbRule")]
    public interface IServiceFabricManagedClusterLbRule
    {
        /// <summary>LB Backend port.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#backend_port ServiceFabricManagedCluster#backend_port}
        /// </remarks>
        [JsiiProperty(name: "backendPort", typeJson: "{\"primitive\":\"number\"}")]
        double BackendPort
        {
            get;
        }

        /// <summary>LB Frontend port.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#frontend_port ServiceFabricManagedCluster#frontend_port}
        /// </remarks>
        [JsiiProperty(name: "frontendPort", typeJson: "{\"primitive\":\"number\"}")]
        double FrontendPort
        {
            get;
        }

        /// <summary>Protocol for the probe.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#probe_protocol ServiceFabricManagedCluster#probe_protocol}
        /// </remarks>
        [JsiiProperty(name: "probeProtocol", typeJson: "{\"primitive\":\"string\"}")]
        string ProbeProtocol
        {
            get;
        }

        /// <summary>The transport protocol used in this rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#protocol ServiceFabricManagedCluster#protocol}
        /// </remarks>
        [JsiiProperty(name: "protocol", typeJson: "{\"primitive\":\"string\"}")]
        string Protocol
        {
            get;
        }

        /// <summary>Path for the probe to check, when probe protocol is set to `http`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#probe_request_path ServiceFabricManagedCluster#probe_request_path}
        /// </remarks>
        [JsiiProperty(name: "probeRequestPath", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ProbeRequestPath
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IServiceFabricManagedClusterLbRule), fullyQualifiedName: "azurerm.serviceFabricManagedCluster.ServiceFabricManagedClusterLbRule")]
        internal sealed class _Proxy : DeputyBase, azurerm.ServiceFabricManagedCluster.IServiceFabricManagedClusterLbRule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>LB Backend port.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#backend_port ServiceFabricManagedCluster#backend_port}
            /// </remarks>
            [JsiiProperty(name: "backendPort", typeJson: "{\"primitive\":\"number\"}")]
            public double BackendPort
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>LB Frontend port.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#frontend_port ServiceFabricManagedCluster#frontend_port}
            /// </remarks>
            [JsiiProperty(name: "frontendPort", typeJson: "{\"primitive\":\"number\"}")]
            public double FrontendPort
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Protocol for the probe.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#probe_protocol ServiceFabricManagedCluster#probe_protocol}
            /// </remarks>
            [JsiiProperty(name: "probeProtocol", typeJson: "{\"primitive\":\"string\"}")]
            public string ProbeProtocol
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The transport protocol used in this rule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#protocol ServiceFabricManagedCluster#protocol}
            /// </remarks>
            [JsiiProperty(name: "protocol", typeJson: "{\"primitive\":\"string\"}")]
            public string Protocol
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Path for the probe to check, when probe protocol is set to `http`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#probe_request_path ServiceFabricManagedCluster#probe_request_path}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "probeRequestPath", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ProbeRequestPath
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
