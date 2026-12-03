using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ManagedLustreFileSystem
{
    [JsiiInterface(nativeType: typeof(IManagedLustreFileSystemMaintenanceWindow), fullyQualifiedName: "azurerm.managedLustreFileSystem.ManagedLustreFileSystemMaintenanceWindow")]
    public interface IManagedLustreFileSystemMaintenanceWindow
    {
        /// <summary>The day of the week on which the maintenance window will occur.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#day_of_week ManagedLustreFileSystem#day_of_week}
        /// </remarks>
        [JsiiProperty(name: "dayOfWeek", typeJson: "{\"primitive\":\"string\"}")]
        string DayOfWeek
        {
            get;
        }

        /// <summary>The time of day (in UTC) to start the maintenance window.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#time_of_day_in_utc ManagedLustreFileSystem#time_of_day_in_utc}
        /// </remarks>
        [JsiiProperty(name: "timeOfDayInUtc", typeJson: "{\"primitive\":\"string\"}")]
        string TimeOfDayInUtc
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IManagedLustreFileSystemMaintenanceWindow), fullyQualifiedName: "azurerm.managedLustreFileSystem.ManagedLustreFileSystemMaintenanceWindow")]
        internal sealed class _Proxy : DeputyBase, azurerm.ManagedLustreFileSystem.IManagedLustreFileSystemMaintenanceWindow
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The day of the week on which the maintenance window will occur.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#day_of_week ManagedLustreFileSystem#day_of_week}
            /// </remarks>
            [JsiiProperty(name: "dayOfWeek", typeJson: "{\"primitive\":\"string\"}")]
            public string DayOfWeek
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The time of day (in UTC) to start the maintenance window.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#time_of_day_in_utc ManagedLustreFileSystem#time_of_day_in_utc}
            /// </remarks>
            [JsiiProperty(name: "timeOfDayInUtc", typeJson: "{\"primitive\":\"string\"}")]
            public string TimeOfDayInUtc
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
