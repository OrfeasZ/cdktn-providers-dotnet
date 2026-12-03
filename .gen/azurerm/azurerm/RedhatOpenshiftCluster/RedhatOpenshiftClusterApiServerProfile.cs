using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.RedhatOpenshiftCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.redhatOpenshiftCluster.RedhatOpenshiftClusterApiServerProfile")]
    public class RedhatOpenshiftClusterApiServerProfile : azurerm.RedhatOpenshiftCluster.IRedhatOpenshiftClusterApiServerProfile
    {
        /// <summary>Cluster API server visibility.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redhat_openshift_cluster#visibility RedhatOpenshiftCluster#visibility}
        /// </remarks>
        [JsiiProperty(name: "visibility", typeJson: "{\"primitive\":\"string\"}")]
        public string Visibility
        {
            get;
            set;
        }
    }
}
