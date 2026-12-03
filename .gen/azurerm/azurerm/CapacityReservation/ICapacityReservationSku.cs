using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CapacityReservation
{
    [JsiiInterface(nativeType: typeof(ICapacityReservationSku), fullyQualifiedName: "azurerm.capacityReservation.CapacityReservationSku")]
    public interface ICapacityReservationSku
    {
        /// <summary>The number of instances to be reserved.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/capacity_reservation#capacity CapacityReservation#capacity}
        /// </remarks>
        [JsiiProperty(name: "capacity", typeJson: "{\"primitive\":\"number\"}")]
        double Capacity
        {
            get;
        }

        /// <summary>Name of the SKU, such as `Standard_F2`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/capacity_reservation#name CapacityReservation#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ICapacityReservationSku), fullyQualifiedName: "azurerm.capacityReservation.CapacityReservationSku")]
        internal sealed class _Proxy : DeputyBase, azurerm.CapacityReservation.ICapacityReservationSku
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The number of instances to be reserved.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/capacity_reservation#capacity CapacityReservation#capacity}
            /// </remarks>
            [JsiiProperty(name: "capacity", typeJson: "{\"primitive\":\"number\"}")]
            public double Capacity
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Name of the SKU, such as `Standard_F2`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/capacity_reservation#name CapacityReservation#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
