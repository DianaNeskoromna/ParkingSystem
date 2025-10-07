Parking Management System - Project Documentation

The project consists of three parts:

Backend - handles requests, stores data, and manages business logic.

Web application - displays parking lots on a map and shows available spaces.

Mobile application (MAUI) - allows users to interact with the system from a mobile device.

The system stores information about parking lots, parking spaces, their status (available, occupied, under maintenance), change history, and each parking record (vehicle plate, time, and price).

Main features:

Display parking lots and free spaces on a map.

Automatically assign a random free space when parking starts.

Check for available spots (if none are free, show a warning).

Automatically record all status changes.

Finished parking sessions cannot be edited or deleted.

View monthly statistics of completed parking sessions.

Run instructions

Start the backend project first.
Enable HTTP and make sure the server is running (for example, on http://localhost:5000).

Then start the web application.
Check that it points to the same server address.
When started, the web app should load data from the backend and display the parking map.

Finally, start the MAUI application.
Make sure it also uses the same backend address.

If the web or mobile app cannot load data, verify that the backend is running and that the server address is set correctly.