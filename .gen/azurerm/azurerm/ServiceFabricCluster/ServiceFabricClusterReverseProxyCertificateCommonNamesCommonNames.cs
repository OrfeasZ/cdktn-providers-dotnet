using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.serviceFabricCluster.ServiceFabricClusterReverseProxyCertificateCommonNamesCommonNames")]
    public class ServiceFabricClusterReverseProxyCertificateCommonNamesCommonNames : azurerm.ServiceFabricCluster.IServiceFabricClusterReverseProxyCertificateCommonNamesCommonNames
    {
        /// <summary>The common or subject name of the certificate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#certificate_common_name ServiceFabricCluster#certificate_common_name}
        /// </remarks>
        [JsiiProperty(name: "certificateCommonName", typeJson: "{\"primitive\":\"string\"}")]
        public string CertificateCommonName
        {
            get;
            set;
        }

        /// <summary>The Issuer Thumbprint of the Certificate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#certificate_issuer_thumbprint ServiceFabricCluster#certificate_issuer_thumbprint}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "certificateIssuerThumbprint", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CertificateIssuerThumbprint
        {
            get;
            set;
        }
    }
}
