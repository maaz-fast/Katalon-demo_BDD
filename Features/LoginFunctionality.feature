Feature: Login Functionality

Scenario: Valid Login
Given User is on CURA homepage
When User clicks on Make Appointment
And User enters valid username and password
And User clicks login button
Then User should see Make Appointment page

Scenario: Invalid Login
Given User is on CURA homepage
When User clicks on Make Appointment
And User enters invalid username and password
And User clicks login button
Then User should see login failed message

Scenario: Empty Login
Given User is on CURA homepage
When User clicks on Make Appointment
And User clicks login button
Then User should see login failed message
