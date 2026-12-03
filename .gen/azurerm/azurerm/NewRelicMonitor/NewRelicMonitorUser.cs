using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NewRelicMonitor
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.newRelicMonitor.NewRelicMonitorUser")]
    public class NewRelicMonitorUser : azurerm.NewRelicMonitor.INewRelicMonitorUser
    {
        /// <summary>The user Email.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/new_relic_monitor#email NewRelicMonitor#email}
        /// </remarks>
        [JsiiProperty(name: "email", typeJson: "{\"primitive\":\"string\"}")]
        public string Email
        {
            get;
            set;
        }

        /// <summary>The first name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/new_relic_monitor#first_name NewRelicMonitor#first_name}
        /// </remarks>
        [JsiiProperty(name: "firstName", typeJson: "{\"primitive\":\"string\"}")]
        public string FirstName
        {
            get;
            set;
        }

        /// <summary>The last name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/new_relic_monitor#last_name NewRelicMonitor#last_name}
        /// </remarks>
        [JsiiProperty(name: "lastName", typeJson: "{\"primitive\":\"string\"}")]
        public string LastName
        {
            get;
            set;
        }

        /// <summary>The contact phone number.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/new_relic_monitor#phone_number NewRelicMonitor#phone_number}
        /// </remarks>
        [JsiiProperty(name: "phoneNumber", typeJson: "{\"primitive\":\"string\"}")]
        public string PhoneNumber
        {
            get;
            set;
        }
    }
}
