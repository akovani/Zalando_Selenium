Feature: Scrape products from Zalando website
    As a user
    I want to scrape information about the three newest products from the Zalando website
    So that I can save the information to a JSON file

@mytag
Scenario: Scrape product information and save to JSON file
	Given I have scraped the three newest products from the Zalando website
	When I save the information to a JSON file
	And I read out the information from the JSON File
	Then the JSON file should contain the information about the three newest products
	And the information from the scraped products will be printed on the console
