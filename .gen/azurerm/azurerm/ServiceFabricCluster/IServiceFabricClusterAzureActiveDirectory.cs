using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricCluster
{
    [JsiiInterface(nativeType: typeof(IServiceFabricClusterAzureActiveDirectory), fullyQualifiedName: "azurerm.serviceFabricCluster.ServiceFabricClusterAzureActiveDirectory")]
    public interface IServiceFabricClusterAzureActiveDirectory
    {
        /// <summary>The Azure Active Directory Client ID which should be used for the Client Application.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#client_application_id ServiceFabricCluster#client_application_id}
        /// </remarks>
        [JsiiProperty(name: "clientApplicationId", typeJson: "{\"primitive\":\"string\"}")]
        string ClientApplicationId
        {
            get;
        }

        /// <summary>The Azure Active Directory Cluster Application ID.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#cluster_application_id ServiceFabricCluster#cluster_application_id}
        /// </remarks>
        [JsiiProperty(name: "clusterApplicationId", typeJson: "{\"primitive\":\"string\"}")]
        string ClusterApplicationId
        {
            get;
        }

        /// <summary>The Azure Active Directory Tenant ID.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#tenant_id ServiceFabricCluster#tenant_id}
        /// </remarks>
        [JsiiProperty(name: "tenantId", typeJson: "{\"primitive\":\"string\"}")]
        string TenantId
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IServiceFabricClusterAzureActiveDirectory), fullyQualifiedName: "azurerm.serviceFabricCluster.ServiceFabricClusterAzureActiveDirectory")]
        internal sealed class _Proxy : DeputyBase, azurerm.ServiceFabricCluster.IServiceFabricClusterAzureActiveDirectory
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Azure Active Directory Client ID which should be used for the Client Application.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#client_application_id ServiceFabricCluster#client_application_id}
            /// </remarks>
            [JsiiProperty(name: "clientApplicationId", typeJson: "{\"primitive\":\"string\"}")]
            public string ClientApplicationId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Azure Active Directory Cluster Application ID.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#cluster_application_id ServiceFabricCluster#cluster_application_id}
            /// </remarks>
            [JsiiProperty(name: "clusterApplicationId", typeJson: "{\"primitive\":\"string\"}")]
            public string ClusterApplicationId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Azure Active Directory Tenant ID.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#tenant_id ServiceFabricCluster#tenant_id}
            /// </remarks>
            [JsiiProperty(name: "tenantId", typeJson: "{\"primitive\":\"string\"}")]
            public string TenantId
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
