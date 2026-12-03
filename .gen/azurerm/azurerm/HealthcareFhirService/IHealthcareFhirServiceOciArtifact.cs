using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.HealthcareFhirService
{
    [JsiiInterface(nativeType: typeof(IHealthcareFhirServiceOciArtifact), fullyQualifiedName: "azurerm.healthcareFhirService.HealthcareFhirServiceOciArtifact")]
    public interface IHealthcareFhirServiceOciArtifact
    {
        /// <summary>An Azure container registry used for export operations of the service instance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/healthcare_fhir_service#login_server HealthcareFhirService#login_server}
        /// </remarks>
        [JsiiProperty(name: "loginServer", typeJson: "{\"primitive\":\"string\"}")]
        string LoginServer
        {
            get;
        }

        /// <summary>A digest of an image within Azure container registry used for export operations of the service instance to narrow the artifacts down.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/healthcare_fhir_service#digest HealthcareFhirService#digest}
        /// </remarks>
        [JsiiProperty(name: "digest", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Digest
        {
            get
            {
                return null;
            }
        }

        /// <summary>An image within Azure container registry used for export operations of the service instance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/healthcare_fhir_service#image_name HealthcareFhirService#image_name}
        /// </remarks>
        [JsiiProperty(name: "imageName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ImageName
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IHealthcareFhirServiceOciArtifact), fullyQualifiedName: "azurerm.healthcareFhirService.HealthcareFhirServiceOciArtifact")]
        internal sealed class _Proxy : DeputyBase, azurerm.HealthcareFhirService.IHealthcareFhirServiceOciArtifact
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>An Azure container registry used for export operations of the service instance.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/healthcare_fhir_service#login_server HealthcareFhirService#login_server}
            /// </remarks>
            [JsiiProperty(name: "loginServer", typeJson: "{\"primitive\":\"string\"}")]
            public string LoginServer
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A digest of an image within Azure container registry used for export operations of the service instance to narrow the artifacts down.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/healthcare_fhir_service#digest HealthcareFhirService#digest}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "digest", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Digest
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>An image within Azure container registry used for export operations of the service instance.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/healthcare_fhir_service#image_name HealthcareFhirService#image_name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "imageName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ImageName
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
