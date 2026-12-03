using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.HealthcareDicomService
{
    [JsiiInterface(nativeType: typeof(IHealthcareDicomServiceStorage), fullyQualifiedName: "azurerm.healthcareDicomService.HealthcareDicomServiceStorage")]
    public interface IHealthcareDicomServiceStorage
    {
        /// <summary>The filesystem name of connected Storage Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/healthcare_dicom_service#file_system_name HealthcareDicomService#file_system_name}
        /// </remarks>
        [JsiiProperty(name: "fileSystemName", typeJson: "{\"primitive\":\"string\"}")]
        string FileSystemName
        {
            get;
        }

        /// <summary>The resource ID of connected Storage Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/healthcare_dicom_service#storage_account_id HealthcareDicomService#storage_account_id}
        /// </remarks>
        [JsiiProperty(name: "storageAccountId", typeJson: "{\"primitive\":\"string\"}")]
        string StorageAccountId
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IHealthcareDicomServiceStorage), fullyQualifiedName: "azurerm.healthcareDicomService.HealthcareDicomServiceStorage")]
        internal sealed class _Proxy : DeputyBase, azurerm.HealthcareDicomService.IHealthcareDicomServiceStorage
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The filesystem name of connected Storage Account.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/healthcare_dicom_service#file_system_name HealthcareDicomService#file_system_name}
            /// </remarks>
            [JsiiProperty(name: "fileSystemName", typeJson: "{\"primitive\":\"string\"}")]
            public string FileSystemName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The resource ID of connected Storage Account.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/healthcare_dicom_service#storage_account_id HealthcareDicomService#storage_account_id}
            /// </remarks>
            [JsiiProperty(name: "storageAccountId", typeJson: "{\"primitive\":\"string\"}")]
            public string StorageAccountId
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
