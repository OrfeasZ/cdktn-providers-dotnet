using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    [JsiiInterface(nativeType: typeof(IBatchPoolNetworkConfigurationEndpointConfiguration), fullyQualifiedName: "azurerm.batchPool.BatchPoolNetworkConfigurationEndpointConfiguration")]
    public interface IBatchPoolNetworkConfigurationEndpointConfiguration
    {
        /// <summary>The port number on the compute node.</summary>
        /// <remarks>
        /// Acceptable values are between <c>1</c> and <c>65535</c> except for <c>29876</c>, <c>29877</c> as these are reserved.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#backend_port BatchPool#backend_port}
        /// </remarks>
        [JsiiProperty(name: "backendPort", typeJson: "{\"primitive\":\"number\"}")]
        double BackendPort
        {
            get;
        }

        /// <summary>The range of external ports that will be used to provide inbound access to the backendPort on individual compute nodes in the format of `1000-1100`.</summary>
        /// <remarks>
        /// Acceptable values range between <c>1</c> and <c>65534</c> except ports from <c>50000</c> to <c>55000</c> which are reserved by the Batch service. All ranges within a pool must be distinct and cannot overlap.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#frontend_port_range BatchPool#frontend_port_range}
        /// </remarks>
        [JsiiProperty(name: "frontendPortRange", typeJson: "{\"primitive\":\"string\"}")]
        string FrontendPortRange
        {
            get;
        }

        /// <summary>The name of the endpoint.</summary>
        /// <remarks>
        /// The name must be unique within a Batch pool, can contain letters, numbers, underscores, periods, and hyphens. Names must start with a letter or number, must end with a letter, number, or underscore, and cannot exceed 77 characters.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#name BatchPool#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The protocol of the endpoint.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#protocol BatchPool#protocol}
        /// </remarks>
        [JsiiProperty(name: "protocol", typeJson: "{\"primitive\":\"string\"}")]
        string Protocol
        {
            get;
        }

        /// <summary>network_security_group_rules block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#network_security_group_rules BatchPool#network_security_group_rules}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.BatchPool.IBatchPoolNetworkConfigurationEndpointConfigurationNetworkSecurityGroupRules" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "networkSecurityGroupRules", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.batchPool.BatchPoolNetworkConfigurationEndpointConfigurationNetworkSecurityGroupRules\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? NetworkSecurityGroupRules
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IBatchPoolNetworkConfigurationEndpointConfiguration), fullyQualifiedName: "azurerm.batchPool.BatchPoolNetworkConfigurationEndpointConfiguration")]
        internal sealed class _Proxy : DeputyBase, azurerm.BatchPool.IBatchPoolNetworkConfigurationEndpointConfiguration
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The port number on the compute node.</summary>
            /// <remarks>
            /// Acceptable values are between <c>1</c> and <c>65535</c> except for <c>29876</c>, <c>29877</c> as these are reserved.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#backend_port BatchPool#backend_port}
            /// </remarks>
            [JsiiProperty(name: "backendPort", typeJson: "{\"primitive\":\"number\"}")]
            public double BackendPort
            {
                get => GetInstanceProperty<double>()!;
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
                get => GetInstanceProperty<string>()!;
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
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The protocol of the endpoint.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#protocol BatchPool#protocol}
            /// </remarks>
            [JsiiProperty(name: "protocol", typeJson: "{\"primitive\":\"string\"}")]
            public string Protocol
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>network_security_group_rules block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#network_security_group_rules BatchPool#network_security_group_rules}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.BatchPool.IBatchPoolNetworkConfigurationEndpointConfigurationNetworkSecurityGroupRules" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "networkSecurityGroupRules", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.batchPool.BatchPoolNetworkConfigurationEndpointConfigurationNetworkSecurityGroupRules\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? NetworkSecurityGroupRules
            {
                get => GetInstanceProperty<object?>();
            }
        }
    }
}
