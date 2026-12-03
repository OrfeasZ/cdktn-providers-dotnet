using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.LogicAppActionHttp
{
    [JsiiInterface(nativeType: typeof(ILogicAppActionHttpRunAfter), fullyQualifiedName: "azurerm.logicAppActionHttp.LogicAppActionHttpRunAfter")]
    public interface ILogicAppActionHttpRunAfter
    {
        /// <summary>The name of the precedent HTTP Action.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/logic_app_action_http#action_name LogicAppActionHttp#action_name}
        /// </remarks>
        [JsiiProperty(name: "actionName", typeJson: "{\"primitive\":\"string\"}")]
        string ActionName
        {
            get;
        }

        /// <summary>The expected result of the precedent HTTP Action, only after which the current HTTP Action will be triggered.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/logic_app_action_http#action_result LogicAppActionHttp#action_result}
        /// </remarks>
        [JsiiProperty(name: "actionResult", typeJson: "{\"primitive\":\"string\"}")]
        string ActionResult
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ILogicAppActionHttpRunAfter), fullyQualifiedName: "azurerm.logicAppActionHttp.LogicAppActionHttpRunAfter")]
        internal sealed class _Proxy : DeputyBase, azurerm.LogicAppActionHttp.ILogicAppActionHttpRunAfter
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the precedent HTTP Action.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/logic_app_action_http#action_name LogicAppActionHttp#action_name}
            /// </remarks>
            [JsiiProperty(name: "actionName", typeJson: "{\"primitive\":\"string\"}")]
            public string ActionName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The expected result of the precedent HTTP Action, only after which the current HTTP Action will be triggered.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/logic_app_action_http#action_result LogicAppActionHttp#action_result}
            /// </remarks>
            [JsiiProperty(name: "actionResult", typeJson: "{\"primitive\":\"string\"}")]
            public string ActionResult
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
