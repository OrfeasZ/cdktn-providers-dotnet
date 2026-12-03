using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.RouteMap
{
    [JsiiInterface(nativeType: typeof(IRouteMapRuleActionParameter), fullyQualifiedName: "azurerm.routeMap.RouteMapRuleActionParameter")]
    public interface IRouteMapRuleActionParameter
    {
        /// <summary>A list of AS paths.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/route_map#as_path RouteMap#as_path}
        /// </remarks>
        [JsiiProperty(name: "asPath", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? AsPath
        {
            get
            {
                return null;
            }
        }

        /// <summary>A list of BGP communities.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/route_map#community RouteMap#community}
        /// </remarks>
        [JsiiProperty(name: "community", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? Community
        {
            get
            {
                return null;
            }
        }

        /// <summary>A list of route prefixes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/route_map#route_prefix RouteMap#route_prefix}
        /// </remarks>
        [JsiiProperty(name: "routePrefix", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? RoutePrefix
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IRouteMapRuleActionParameter), fullyQualifiedName: "azurerm.routeMap.RouteMapRuleActionParameter")]
        internal sealed class _Proxy : DeputyBase, azurerm.RouteMap.IRouteMapRuleActionParameter
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of AS paths.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/route_map#as_path RouteMap#as_path}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "asPath", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? AsPath
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>A list of BGP communities.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/route_map#community RouteMap#community}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "community", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? Community
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>A list of route prefixes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/route_map#route_prefix RouteMap#route_prefix}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "routePrefix", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? RoutePrefix
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
