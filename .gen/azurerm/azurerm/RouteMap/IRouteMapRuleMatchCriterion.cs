using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.RouteMap
{
    [JsiiInterface(nativeType: typeof(IRouteMapRuleMatchCriterion), fullyQualifiedName: "azurerm.routeMap.RouteMapRuleMatchCriterion")]
    public interface IRouteMapRuleMatchCriterion
    {
        /// <summary>The match condition to apply the rule of the Route Map.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/route_map#match_condition RouteMap#match_condition}
        /// </remarks>
        [JsiiProperty(name: "matchCondition", typeJson: "{\"primitive\":\"string\"}")]
        string MatchCondition
        {
            get;
        }

        /// <summary>A list of AS paths which this criterion matches.</summary>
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

        /// <summary>A list of BGP communities which this criterion matches.</summary>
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

        /// <summary>A list of route prefixes which this criterion matches.</summary>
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

        [JsiiTypeProxy(nativeType: typeof(IRouteMapRuleMatchCriterion), fullyQualifiedName: "azurerm.routeMap.RouteMapRuleMatchCriterion")]
        internal sealed class _Proxy : DeputyBase, azurerm.RouteMap.IRouteMapRuleMatchCriterion
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The match condition to apply the rule of the Route Map.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/route_map#match_condition RouteMap#match_condition}
            /// </remarks>
            [JsiiProperty(name: "matchCondition", typeJson: "{\"primitive\":\"string\"}")]
            public string MatchCondition
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A list of AS paths which this criterion matches.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/route_map#as_path RouteMap#as_path}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "asPath", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? AsPath
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>A list of BGP communities which this criterion matches.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/route_map#community RouteMap#community}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "community", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? Community
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>A list of route prefixes which this criterion matches.</summary>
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
