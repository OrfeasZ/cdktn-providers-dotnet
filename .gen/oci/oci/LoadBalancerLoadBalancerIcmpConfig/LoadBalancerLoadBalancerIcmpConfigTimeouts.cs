using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.LoadBalancerLoadBalancerIcmpConfig
{
    [JsiiByValue(fqn: "oci.loadBalancerLoadBalancerIcmpConfig.LoadBalancerLoadBalancerIcmpConfigTimeouts")]
    public class LoadBalancerLoadBalancerIcmpConfigTimeouts : oci.LoadBalancerLoadBalancerIcmpConfig.ILoadBalancerLoadBalancerIcmpConfigTimeouts
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/load_balancer_load_balancer_icmp_config#create LoadBalancerLoadBalancerIcmpConfigA#create}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "create", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Create
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/load_balancer_load_balancer_icmp_config#delete LoadBalancerLoadBalancerIcmpConfigA#delete}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "delete", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Delete
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/load_balancer_load_balancer_icmp_config#update LoadBalancerLoadBalancerIcmpConfigA#update}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "update", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Update
        {
            get;
            set;
        }
    }
}
