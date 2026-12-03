using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.batchPool.BatchPoolNetworkConfigurationEndpointConfiguration")]
    public class BatchPoolNetworkConfigurationEndpointConfiguration : azurerm.BatchPool.IBatchPoolNetworkConfigurationEndpointConfiguration
    {
        /// <summary>The port number on the compute node.</summary>
        /// <remarks>
        /// Acceptable values are between <c>1</c> and <c>65535</c> except for <c>29876</c>, <c>29877</c> as these are reserved.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#backend_port BatchPool#backend_port}
        /// </remarks>
        [JsiiProperty(name: "backendPort", typeJson: "{\"primitive\":\"number\"}")]
        public double BackendPort
        {
            get;
            set;
        }

        /// <summary>The range of external ports that will be used to provide inbound access to the backendPort on individual compute nodes in the format of `1000-1100`.</summary>
        /// <remarks>
        /// Acceptable values range between <c>1</c> and <c>65534</c> except ports from <c>50000</c> to <c>55000</c> which are reserved by the Batch service. All ranges within a pool must be distinct and cannot overlap.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#frontend_port_range BatchPool#frontend_port_range}
        /// </remarks>
        [JsiiProperty(name: "frontendPortRange", typeJson: "{\"primitive\":\"string\"}")]
        public string FrontendPortRange
        {
            get;
            set;
        }

        /// <summary>The name of the endpoint.</summary>
        /// <remarks>
        /// The name must be unique within a Batch pool, can contain letters, numbers, underscores, periods, and hyphens. Names must start with a letter or number, must end with a letter, number, or underscore, and cannot exceed 77 characters.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#name BatchPool#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The protocol of the endpoint.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#protocol BatchPool#protocol}
        /// </remarks>
        [JsiiProperty(name: "protocol", typeJson: "{\"primitive\":\"string\"}")]
        public string Protocol
        {
            get;
            set;
        }

        private object? _networkSecurityGroupRules;

        /// <summary>network_security_group_rules block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#network_security_group_rules BatchPool#network_security_group_rules}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.BatchPool.IBatchPoolNetworkConfigurationEndpointConfigurationNetworkSecurityGroupRules" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "networkSecurityGroupRules", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.batchPool.BatchPoolNetworkConfigurationEndpointConfigurationNetworkSecurityGroupRules\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? NetworkSecurityGroupRules
        {
            get => _networkSecurityGroupRules;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case azurerm.BatchPool.IBatchPoolNetworkConfigurationEndpointConfigurationNetworkSecurityGroupRules[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(azurerm.BatchPool.IBatchPoolNetworkConfigurationEndpointConfigurationNetworkSecurityGroupRules).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _networkSecurityGroupRules = value;
            }
        }
    }
}
