using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StackHciDeploymentSetting
{
    [JsiiInterface(nativeType: typeof(IStackHciDeploymentSettingScaleUnitOptionalService), fullyQualifiedName: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitOptionalService")]
    public interface IStackHciDeploymentSettingScaleUnitOptionalService
    {
        /// <summary>The name of custom location. A custom location will be created after the deployment is completed.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#custom_location StackHciDeploymentSetting#custom_location}
        /// </remarks>
        [JsiiProperty(name: "customLocation", typeJson: "{\"primitive\":\"string\"}")]
        string CustomLocation
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IStackHciDeploymentSettingScaleUnitOptionalService), fullyQualifiedName: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitOptionalService")]
        internal sealed class _Proxy : DeputyBase, azurerm.StackHciDeploymentSetting.IStackHciDeploymentSettingScaleUnitOptionalService
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of custom location. A custom location will be created after the deployment is completed.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#custom_location StackHciDeploymentSetting#custom_location}
            /// </remarks>
            [JsiiProperty(name: "customLocation", typeJson: "{\"primitive\":\"string\"}")]
            public string CustomLocation
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
