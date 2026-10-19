# CGI-Number-Game-Coursework-Original

Original C# CGI number-comparison coursework, preserved separately from the maintained version.

Personal identifiers have been removed from this preserved copy.

This historical version predates fixes in the maintained game. Build logs and generated binaries are excluded.

# CGI Number Comparison Game

C# .NET 8 Console Application running as Apache CGI on Ubuntu Linux

## 1. Assignment Overview

This project implements a dynamic CGI based web application that:

* Displays two randomly generated numbers
* Instructs the user to click on the larger number
* Displays whether the selection was correct or incorrect
* Allows the user to try again


The program does not run in an infinite loop. Instead, each HTTP request executes independently, which is the correct design for CGI applications , and this application clears the browsers cache.


## 2. System Requirements

* Ubuntu Linux
* Apache 2
* .NET 8 SDK
* CGI module enabled in Apache

## 3. Installation Instructions

3.1 Install .NET 8 SDK in the terminal


   sudo apt update
   sudo apt install dotnet-sdk-8.0

   Verify installation:

   dotnet --version

3.2 Install Apache

   sudo apt install apache2


   Enable the CGI module:


   sudo a2enmod cgid
   sudo systemctl restart apache2


3.3 Confirm CGI Directory Configuration

   Open:


   sudo nano /etc/apache2/conf-enabled/serve-cgi-bin.conf


   Ensure the following configuration exists:


   ScriptAlias /cgi-bin/ /usr/lib/cgi-bin/

   <Directory "/usr/lib/cgi-bin">
      AllowOverride None
      Options +ExecCGI -MultiViews +SymLinksIfOwnerMatch
      Require all granted
   </Directory>


   Restart Apache:


   sudo systemctl restart apache2


## 4. Building the Project

Navigate to the project root directory:

cd /path/to/game


Clean previous builds:


rm -rf bin
rm -rf obj


Publish as a self contained Linux executable:

dotnet publish -c Release -r linux-x64 --self-contained true


This produces a native executable suitable for CGI execution.


## 5. Deploying to Apache

Navigate to the publish directory:

cd bin/Release/net8.0/linux-x64/publish


Copy all files to the CGI directory:

sudo rm -f /usr/lib/cgi-bin/*
sudo cp * /usr/lib/cgi-bin/
sudo chmod 755 /usr/lib/cgi-bin/game
sudo chown -R www-data:www-data /usr/lib/cgi-bin/
sudo systemctl restart apache2


Absolute paths are important. The CGI executable must reside in:


/usr/lib/cgi-bin/


## 6. Running the Application

Open a browser inside the Ubuntu VM and navigate to:


http://localhost/cgi-bin/game


## 7. Browser Caching Prevention

To prevent the browser from caching previously generated numbers, the following meta tag is included in the HTML header:

<meta http-equiv="Cache-Control" content="no-cache">

This ensures that a fresh request is made for each round , therefore not needing a loop.

## 8. Conclusion

This implementation satisfies the assignment requirements by:

* Using CGI for dynamic content generation
* Generating unpredictable random values
* Displaying hyperlinks using HTML anchor tags
* Handling correct and incorrect responses
* Preventing browser caching
* Avoiding infinite loops in favour of proper request based execution

The application demonstrates correct usage of:

* Apache CGI execution
* Absolute file paths
* Self contained .NET publishing
* Query string handling in C#
