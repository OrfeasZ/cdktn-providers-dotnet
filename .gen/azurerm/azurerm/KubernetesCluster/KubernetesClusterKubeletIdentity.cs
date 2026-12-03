using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    [JsiiByValue(fqn: "azurerm.kubernetesCluster.KubernetesClusterKubeletIdentity")]
    public class KubernetesClusterKubeletIdentity : azurerm.KubernetesCluster.IKubernetesClusterKubeletIdentity
    {
        /// <summary>The Client ID of the user-defined Managed Identity to be assigned to the Kubelets.</summary>
        /// <remarks>
        /// If not specified a Managed Identity is created automatically.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#client_id KubernetesCluster#client_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "clientId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ClientId
        {
            get;
            set;
        }

        /// <summary>The Object ID of the user-defined Managed Identity assigned to the Kubelets.</summary>
        /// <remarks>
        /// If not specified a Managed Identity is created automatically.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#object_id KubernetesCluster#object_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "objectId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ObjectId
        {
            get;
            set;
        }

        /// <summary>The ID of the User Assigned Identity assigned to the Kubelets.</summary>
        /// <remarks>
        /// If not specified a Managed Identity is created automatically.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#user_assigned_identity_id KubernetesCluster#user_assigned_identity_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "userAssignedIdentityId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? UserAssignedIdentityId
        {
            get;
            set;
        }
    }
}
