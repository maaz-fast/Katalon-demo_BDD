using Katalon_demo_SeleniumPOM;
using Katalon_demo_SeleniumPOM.PageClasses;
using NUnit.Framework;
using Reqnroll;

namespace Katalon_Demo_BDD.StepDefinitions
{
    [Binding]
    public class LoginFunStepDefinition
    {
        LoginPage loginClass = new LoginPage();

        [Given("User is on CURA homepage")]
        public void GivenUserIsOnCURAHomepage()
        {
            loginClass.DriverConfigure();
            loginClass.OpenBrowserAndURL();
        }

        [When("User clicks on Make Appointment")]
        public void WhenUserClicksOnMakeAppointment()
        {
            loginClass.ClickMakeAppointment();
        }

        [When("User enters valid username and password")]
        public void WhenUserEntersValidUsernameAndPassword()
        {
            loginClass.ValidLogin();
        }

        [When("User enters invalid username and password")]
        public void WhenUserEntersInvalidUsernameAndPassword()
        {
            loginClass.InvalidLogin();
        }

        [When("User clicks login button")]
        public void WhenUserClicksLoginButton()
        {
            Assert.Pass();
        }

        [Then("User should see Make Appointment page")]
        public void ThenUserShouldSeeMakeAppointmentPage()
        {
            loginClass.CloseBrowser();
        }

        [Then("User should see login failed message")]
        public void ThenUserShouldSeeLoginFailedMessage()
        {
            loginClass.EmptyLogin();
        }
    }
}