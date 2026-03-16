Feature: Appointment Booking Functionality

Scenario: Successfully Book an Appointment
    Given User is logged in and on the Make Appointment page
    When User selects facility, program, and enters visit date
    And User adds a comment and clicks on Book Appointment button
    Then User should see "Appointment Confirmation" message