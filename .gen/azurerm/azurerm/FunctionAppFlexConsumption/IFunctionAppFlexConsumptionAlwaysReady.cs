using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.FunctionAppFlexConsumption
{
    [JsiiInterface(nativeType: typeof(IFunctionAppFlexConsumptionAlwaysReady), fullyQualifiedName: "azurerm.functionAppFlexConsumption.FunctionAppFlexConsumptionAlwaysReady")]
    public interface IFunctionAppFlexConsumptionAlwaysReady
    {
        /// <summary>The name of the `always_ready` of the Function App.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/function_app_flex_consumption#name FunctionAppFlexConsumption#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The instance count of the `always_ready` of the Function App.</summary>
        /// <remarks>
        /// The minimum number is <c>0</c>. The total number of <c>instance_count</c> should not exceed the <c>maximum_instance_count</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/function_app_flex_consumption#instance_count FunctionAppFlexConsumption#instance_count}
        /// </remarks>
        [JsiiProperty(name: "instanceCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? InstanceCount
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IFunctionAppFlexConsumptionAlwaysReady), fullyQualifiedName: "azurerm.functionAppFlexConsumption.FunctionAppFlexConsumptionAlwaysReady")]
        internal sealed class _Proxy : DeputyBase, azurerm.FunctionAppFlexConsumption.IFunctionAppFlexConsumptionAlwaysReady
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the `always_ready` of the Function App.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/function_app_flex_consumption#name FunctionAppFlexConsumption#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The instance count of the `always_ready` of the Function App.</summary>
            /// <remarks>
            /// The minimum number is <c>0</c>. The total number of <c>instance_count</c> should not exceed the <c>maximum_instance_count</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/function_app_flex_consumption#instance_count FunctionAppFlexConsumption#instance_count}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "instanceCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? InstanceCount
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
