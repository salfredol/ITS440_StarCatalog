# StarCatalog

C# app that visualizes a SQLite database to model relationships between stars, planets, moons, and a few miscellaneous astronomical objects.

Features include:\
-Bookmarking objects for easier viewing in the main CatalogPage. This feature is also used to allow admins easy access for editing and removal.\
-Admins can promote normal users as well as delete/modify/add objects in the database. There is also a panel where all users and their info are displayed.\
-Astronomical Forecast page makes use of a USNO API (https://aa.usno.navy.mil/data/api) to display information about the sun, moon, and seasons based on
  inputted GPS coordinates (note: they must be entered manually).\
-Constellation page organizing approx. 70 stars by the constellation they appear in.\
-Comparison page where users can select two objects and display their information together.\

Information that can be exported to csv:\
-bookmarked items\
-user activity logs\
-astronomical forecast data

Some objects make use of unique images, while most use generic ones based on their type. Unique images
are only used for objects in our Solar System.
