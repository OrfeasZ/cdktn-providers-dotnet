using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricManagedCluster
{
    [JsiiInterface(nativeType: typeof(IServiceFabricManagedClusterCustomFabricSetting), fullyQualifiedName: "azurerm.serviceFabricManagedCluster.ServiceFabricManagedClusterCustomFabricSetting")]
    public interface IServiceFabricManagedClusterCustomFabricSetting
    {
        /// <summary>Parameter name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#parameter ServiceFabricManagedCluster#parameter}
        /// </remarks>
        [JsiiProperty(name: "parameter", typeJson: "{\"primitive\":\"string\"}")]
        string Parameter
        {
            get;
        }

        /// <summary>Section name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#section ServiceFabricManagedCluster#section}
        /// </remarks>
        [JsiiProperty(name: "section", typeJson: "{\"primitive\":\"string\"}")]
        string Section
        {
            get;
        }

        /// <summary>Parameter value.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#value ServiceFabricManagedCluster#value}
        /// </remarks>
        [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}")]
        string Value
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IServiceFabricManagedClusterCustomFabricSetting), fullyQualifiedName: "azurerm.serviceFabricManagedCluster.ServiceFabricManagedClusterCustomFabricSetting")]
        internal sealed class _Proxy : DeputyBase, azurerm.ServiceFabricManagedCluster.IServiceFabricManagedClusterCustomFabricSetting
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Parameter name.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#parameter ServiceFabricManagedCluster#parameter}
            /// </remarks>
            [JsiiProperty(name: "parameter", typeJson: "{\"primitive\":\"string\"}")]
            public string Parameter
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Section name.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#section ServiceFabricManagedCluster#section}
            /// </remarks>
            [JsiiProperty(name: "section", typeJson: "{\"primitive\":\"string\"}")]
            public string Section
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Parameter value.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#value ServiceFabricManagedCluster#value}
            /// </remarks>
            [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}")]
            public string Value
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
