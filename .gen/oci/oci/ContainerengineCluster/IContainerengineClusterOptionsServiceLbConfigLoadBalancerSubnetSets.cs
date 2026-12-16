using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.ContainerengineCluster
{
    [JsiiInterface(nativeType: typeof(IContainerengineClusterOptionsServiceLbConfigLoadBalancerSubnetSets), fullyQualifiedName: "oci.containerengineCluster.ContainerengineClusterOptionsServiceLbConfigLoadBalancerSubnetSets")]
    public interface IContainerengineClusterOptionsServiceLbConfigLoadBalancerSubnetSets
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/containerengine_cluster#subnet_ids ContainerengineCluster#subnet_ids}.</summary>
        [JsiiProperty(name: "subnetIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] SubnetIds
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/containerengine_cluster#visibility ContainerengineCluster#visibility}.</summary>
        [JsiiProperty(name: "visibility", typeJson: "{\"primitive\":\"string\"}")]
        string Visibility
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IContainerengineClusterOptionsServiceLbConfigLoadBalancerSubnetSets), fullyQualifiedName: "oci.containerengineCluster.ContainerengineClusterOptionsServiceLbConfigLoadBalancerSubnetSets")]
        internal sealed class _Proxy : DeputyBase, oci.ContainerengineCluster.IContainerengineClusterOptionsServiceLbConfigLoadBalancerSubnetSets
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/containerengine_cluster#subnet_ids ContainerengineCluster#subnet_ids}.</summary>
            [JsiiProperty(name: "subnetIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] SubnetIds
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/containerengine_cluster#visibility ContainerengineCluster#visibility}.</summary>
            [JsiiProperty(name: "visibility", typeJson: "{\"primitive\":\"string\"}")]
            public string Visibility
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
