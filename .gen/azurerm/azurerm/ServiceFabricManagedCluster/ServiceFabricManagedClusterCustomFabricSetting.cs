using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricManagedCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.serviceFabricManagedCluster.ServiceFabricManagedClusterCustomFabricSetting")]
    public class ServiceFabricManagedClusterCustomFabricSetting : azurerm.ServiceFabricManagedCluster.IServiceFabricManagedClusterCustomFabricSetting
    {
        /// <summary>Parameter name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#parameter ServiceFabricManagedCluster#parameter}
        /// </remarks>
        [JsiiProperty(name: "parameter", typeJson: "{\"primitive\":\"string\"}")]
        public string Parameter
        {
            get;
            set;
        }

        /// <summary>Section name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#section ServiceFabricManagedCluster#section}
        /// </remarks>
        [JsiiProperty(name: "section", typeJson: "{\"primitive\":\"string\"}")]
        public string Section
        {
            get;
            set;
        }

        /// <summary>Parameter value.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_managed_cluster#value ServiceFabricManagedCluster#value}
        /// </remarks>
        [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}")]
        public string Value
        {
            get;
            set;
        }
    }
}
