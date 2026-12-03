using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StackHciDeploymentSetting
{
    [JsiiInterface(nativeType: typeof(IStackHciDeploymentSettingScaleUnitCluster), fullyQualifiedName: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitCluster")]
    public interface IStackHciDeploymentSettingScaleUnitCluster
    {
        /// <summary>The Azure blob service endpoint, for example, `core.windows.net`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#azure_service_endpoint StackHciDeploymentSetting#azure_service_endpoint}
        /// </remarks>
        [JsiiProperty(name: "azureServiceEndpoint", typeJson: "{\"primitive\":\"string\"}")]
        string AzureServiceEndpoint
        {
            get;
        }

        /// <summary>The Azure Storage Account name of the cloud witness for the Azure Stack HCI cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#cloud_account_name StackHciDeploymentSetting#cloud_account_name}
        /// </remarks>
        [JsiiProperty(name: "cloudAccountName", typeJson: "{\"primitive\":\"string\"}")]
        string CloudAccountName
        {
            get;
        }

        /// <summary>The name of the cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#name StackHciDeploymentSetting#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The fileshare path of the local witness for the Azure Stack HCI cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#witness_path StackHciDeploymentSetting#witness_path}
        /// </remarks>
        [JsiiProperty(name: "witnessPath", typeJson: "{\"primitive\":\"string\"}")]
        string WitnessPath
        {
            get;
        }

        /// <summary>The type of the witness.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#witness_type StackHciDeploymentSetting#witness_type}
        /// </remarks>
        [JsiiProperty(name: "witnessType", typeJson: "{\"primitive\":\"string\"}")]
        string WitnessType
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IStackHciDeploymentSettingScaleUnitCluster), fullyQualifiedName: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitCluster")]
        internal sealed class _Proxy : DeputyBase, azurerm.StackHciDeploymentSetting.IStackHciDeploymentSettingScaleUnitCluster
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Azure blob service endpoint, for example, `core.windows.net`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#azure_service_endpoint StackHciDeploymentSetting#azure_service_endpoint}
            /// </remarks>
            [JsiiProperty(name: "azureServiceEndpoint", typeJson: "{\"primitive\":\"string\"}")]
            public string AzureServiceEndpoint
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Azure Storage Account name of the cloud witness for the Azure Stack HCI cluster.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#cloud_account_name StackHciDeploymentSetting#cloud_account_name}
            /// </remarks>
            [JsiiProperty(name: "cloudAccountName", typeJson: "{\"primitive\":\"string\"}")]
            public string CloudAccountName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the cluster.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#name StackHciDeploymentSetting#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The fileshare path of the local witness for the Azure Stack HCI cluster.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#witness_path StackHciDeploymentSetting#witness_path}
            /// </remarks>
            [JsiiProperty(name: "witnessPath", typeJson: "{\"primitive\":\"string\"}")]
            public string WitnessPath
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The type of the witness.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#witness_type StackHciDeploymentSetting#witness_type}
            /// </remarks>
            [JsiiProperty(name: "witnessType", typeJson: "{\"primitive\":\"string\"}")]
            public string WitnessType
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
