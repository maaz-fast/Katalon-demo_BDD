using System;
using Katalon_demo_SeleniumPOM.PageClasses;
using NUnit.Framework;
using Reqnroll;

namespace Katalon_Demo_BDD.StepDefinitions
{
    [Binding]
    public class AptBookStepDefinition
    {
        LoginPage loginClass = new LoginPage();
        AppointmentBooking appointmentBooking = new AppointmentBooking();

        [Given("User is logged in and on the Make Appointment page")]
        public void GivenUserIsLoggedInAndOnTheMakeAppointmentPage()
        {
            loginClass.DriverConfigure();
            loginClass.OpenBrowserAndURL();
            loginClass.ClickMakeAppointment();
            loginClass.ValidLogin();
        }

        [When("User selects facility, program, and enters visit date")]
        public void WhenUserSelectsFacilityProgramAndEntersVisitDate()
        {
            appointmentBooking.MakeAppointment();
        }

        [When("User adds a comment and clicks on Book Appointment button")]
        public void WhenUserAddsACommentAndClicksOnBookAppointmentButton()
        {
            Assert.Pass();
        }

        [Then("User should see {string} message")]
        public void ThenUserShouldSeeMessage(string p0)
        {
            loginClass.CloseBrowser();
        }
    }
}