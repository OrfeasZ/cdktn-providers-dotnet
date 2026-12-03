using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DataFactoryLinkedServiceAzureDatabricks
{
    [JsiiInterface(nativeType: typeof(IDataFactoryLinkedServiceAzureDatabricksInstancePool), fullyQualifiedName: "azurerm.dataFactoryLinkedServiceAzureDatabricks.DataFactoryLinkedServiceAzureDatabricksInstancePool")]
    public interface IDataFactoryLinkedServiceAzureDatabricksInstancePool
    {
        /// <summary>Spark version of the cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_linked_service_azure_databricks#cluster_version DataFactoryLinkedServiceAzureDatabricks#cluster_version}
        /// </remarks>
        [JsiiProperty(name: "clusterVersion", typeJson: "{\"primitive\":\"string\"}")]
        string ClusterVersion
        {
            get;
        }

        /// <summary>Identifier of the instance pool within the linked ADB instance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_linked_service_azure_databricks#instance_pool_id DataFactoryLinkedServiceAzureDatabricks#instance_pool_id}
        /// </remarks>
        [JsiiProperty(name: "instancePoolId", typeJson: "{\"primitive\":\"string\"}")]
        string InstancePoolId
        {
            get;
        }

        /// <summary>The max number of worker nodes.</summary>
        /// <remarks>
        /// Set this value if you want to enable autoscaling between the <c>min_number_of_workers</c> and this value. Omit this value to use a fixed number of workers defined in the <c>min_number_of_workers</c> property.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_linked_service_azure_databricks#max_number_of_workers DataFactoryLinkedServiceAzureDatabricks#max_number_of_workers}
        /// </remarks>
        [JsiiProperty(name: "maxNumberOfWorkers", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaxNumberOfWorkers
        {
            get
            {
                return null;
            }
        }

        /// <summary>The minimum number of worker nodes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_linked_service_azure_databricks#min_number_of_workers DataFactoryLinkedServiceAzureDatabricks#min_number_of_workers}
        /// </remarks>
        [JsiiProperty(name: "minNumberOfWorkers", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MinNumberOfWorkers
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IDataFactoryLinkedServiceAzureDatabricksInstancePool), fullyQualifiedName: "azurerm.dataFactoryLinkedServiceAzureDatabricks.DataFactoryLinkedServiceAzureDatabricksInstancePool")]
        internal sealed class _Proxy : DeputyBase, azurerm.DataFactoryLinkedServiceAzureDatabricks.IDataFactoryLinkedServiceAzureDatabricksInstancePool
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Spark version of the cluster.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_linked_service_azure_databricks#cluster_version DataFactoryLinkedServiceAzureDatabricks#cluster_version}
            /// </remarks>
            [JsiiProperty(name: "clusterVersion", typeJson: "{\"primitive\":\"string\"}")]
            public string ClusterVersion
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Identifier of the instance pool within the linked ADB instance.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_linked_service_azure_databricks#instance_pool_id DataFactoryLinkedServiceAzureDatabricks#instance_pool_id}
            /// </remarks>
            [JsiiProperty(name: "instancePoolId", typeJson: "{\"primitive\":\"string\"}")]
            public string InstancePoolId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The max number of worker nodes.</summary>
            /// <remarks>
            /// Set this value if you want to enable autoscaling between the <c>min_number_of_workers</c> and this value. Omit this value to use a fixed number of workers defined in the <c>min_number_of_workers</c> property.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_linked_service_azure_databricks#max_number_of_workers DataFactoryLinkedServiceAzureDatabricks#max_number_of_workers}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxNumberOfWorkers", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaxNumberOfWorkers
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The minimum number of worker nodes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_linked_service_azure_databricks#min_number_of_workers DataFactoryLinkedServiceAzureDatabricks#min_number_of_workers}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "minNumberOfWorkers", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MinNumberOfWorkers
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
