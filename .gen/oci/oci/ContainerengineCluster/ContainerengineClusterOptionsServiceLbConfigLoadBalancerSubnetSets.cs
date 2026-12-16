using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.ContainerengineCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "oci.containerengineCluster.ContainerengineClusterOptionsServiceLbConfigLoadBalancerSubnetSets")]
    public class ContainerengineClusterOptionsServiceLbConfigLoadBalancerSubnetSets : oci.ContainerengineCluster.IContainerengineClusterOptionsServiceLbConfigLoadBalancerSubnetSets
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/containerengine_cluster#subnet_ids ContainerengineCluster#subnet_ids}.</summary>
        [JsiiProperty(name: "subnetIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] SubnetIds
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/containerengine_cluster#visibility ContainerengineCluster#visibility}.</summary>
        [JsiiProperty(name: "visibility", typeJson: "{\"primitive\":\"string\"}")]
        public string Visibility
        {
            get;
            set;
        }
    }
}
