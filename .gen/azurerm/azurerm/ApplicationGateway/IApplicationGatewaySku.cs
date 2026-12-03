using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    [JsiiInterface(nativeType: typeof(IApplicationGatewaySku), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewaySku")]
    public interface IApplicationGatewaySku
    {
        /// <summary>The Name of the SKU to use for this Application Gateway.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The Tier of the SKU to use for this Application Gateway.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#tier ApplicationGateway#tier}
        /// </remarks>
        [JsiiProperty(name: "tier", typeJson: "{\"primitive\":\"string\"}")]
        string Tier
        {
            get;
        }

        /// <summary>The Capacity of the SKU to use for this Application Gateway.</summary>
        /// <remarks>
        /// When using a V1 SKU this value must be between <c>1</c> and <c>32</c>, and <c>1</c> to <c>125</c> for a V2 SKU. When using a <c>Basic</c> SKU this property must be between <c>1</c> and <c>2</c>. This property is optional if <c>autoscale_configuration</c> is set.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#capacity ApplicationGateway#capacity}
        /// </remarks>
        [JsiiProperty(name: "capacity", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? Capacity
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IApplicationGatewaySku), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewaySku")]
        internal sealed class _Proxy : DeputyBase, azurerm.ApplicationGateway.IApplicationGatewaySku
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Name of the SKU to use for this Application Gateway.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Tier of the SKU to use for this Application Gateway.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#tier ApplicationGateway#tier}
            /// </remarks>
            [JsiiProperty(name: "tier", typeJson: "{\"primitive\":\"string\"}")]
            public string Tier
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Capacity of the SKU to use for this Application Gateway.</summary>
            /// <remarks>
            /// When using a V1 SKU this value must be between <c>1</c> and <c>32</c>, and <c>1</c> to <c>125</c> for a V2 SKU. When using a <c>Basic</c> SKU this property must be between <c>1</c> and <c>2</c>. This property is optional if <c>autoscale_configuration</c> is set.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#capacity ApplicationGateway#capacity}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "capacity", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? Capacity
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
