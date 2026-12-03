using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.FunctionAppFlexConsumption
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.functionAppFlexConsumption.FunctionAppFlexConsumptionAlwaysReady")]
    public class FunctionAppFlexConsumptionAlwaysReady : azurerm.FunctionAppFlexConsumption.IFunctionAppFlexConsumptionAlwaysReady
    {
        /// <summary>The name of the `always_ready` of the Function App.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/function_app_flex_consumption#name FunctionAppFlexConsumption#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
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
            get;
            set;
        }
    }
}
