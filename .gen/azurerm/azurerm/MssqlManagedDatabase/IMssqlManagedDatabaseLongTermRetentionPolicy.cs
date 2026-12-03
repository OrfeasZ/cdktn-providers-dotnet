using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlManagedDatabase
{
    [JsiiInterface(nativeType: typeof(IMssqlManagedDatabaseLongTermRetentionPolicy), fullyQualifiedName: "azurerm.mssqlManagedDatabase.MssqlManagedDatabaseLongTermRetentionPolicy")]
    public interface IMssqlManagedDatabaseLongTermRetentionPolicy
    {
        /// <summary>The monthly retention policy for an LTR backup in an ISO 8601 format.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_database#monthly_retention MssqlManagedDatabase#monthly_retention}
        /// </remarks>
        [JsiiProperty(name: "monthlyRetention", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? MonthlyRetention
        {
            get
            {
                return null;
            }
        }

        /// <summary>The weekly retention policy for an LTR backup in an ISO 8601 format.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_database#weekly_retention MssqlManagedDatabase#weekly_retention}
        /// </remarks>
        [JsiiProperty(name: "weeklyRetention", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? WeeklyRetention
        {
            get
            {
                return null;
            }
        }

        /// <summary>The week of year to take the yearly backup. Value has to be between `1` and `52`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_database#week_of_year MssqlManagedDatabase#week_of_year}
        /// </remarks>
        [JsiiProperty(name: "weekOfYear", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? WeekOfYear
        {
            get
            {
                return null;
            }
        }

        /// <summary>The yearly retention policy for an LTR backup in an ISO 8601 format.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_database#yearly_retention MssqlManagedDatabase#yearly_retention}
        /// </remarks>
        [JsiiProperty(name: "yearlyRetention", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? YearlyRetention
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMssqlManagedDatabaseLongTermRetentionPolicy), fullyQualifiedName: "azurerm.mssqlManagedDatabase.MssqlManagedDatabaseLongTermRetentionPolicy")]
        internal sealed class _Proxy : DeputyBase, azurerm.MssqlManagedDatabase.IMssqlManagedDatabaseLongTermRetentionPolicy
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The monthly retention policy for an LTR backup in an ISO 8601 format.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_database#monthly_retention MssqlManagedDatabase#monthly_retention}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "monthlyRetention", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? MonthlyRetention
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The weekly retention policy for an LTR backup in an ISO 8601 format.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_database#weekly_retention MssqlManagedDatabase#weekly_retention}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "weeklyRetention", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? WeeklyRetention
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The week of year to take the yearly backup. Value has to be between `1` and `52`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_database#week_of_year MssqlManagedDatabase#week_of_year}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "weekOfYear", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? WeekOfYear
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The yearly retention policy for an LTR backup in an ISO 8601 format.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_database#yearly_retention MssqlManagedDatabase#yearly_retention}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "yearlyRetention", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? YearlyRetention
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
