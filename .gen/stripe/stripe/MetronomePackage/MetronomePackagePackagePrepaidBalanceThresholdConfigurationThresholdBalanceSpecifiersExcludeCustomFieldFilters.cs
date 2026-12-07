using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExcludeCustomFieldFilters")]
    public class MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExcludeCustomFieldFilters : stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExcludeCustomFieldFilters
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#entity MetronomePackage#entity}.</summary>
        [JsiiProperty(name: "entity", typeJson: "{\"primitive\":\"string\"}")]
        public string Entity
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#key MetronomePackage#key}.</summary>
        [JsiiProperty(name: "key", typeJson: "{\"primitive\":\"string\"}")]
        public string Key
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#value MetronomePackage#value}.</summary>
        [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}")]
        public string Value
        {
            get;
            set;
        }
    }
}
