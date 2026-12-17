# ROLE-with-Session
Assignment: Login, Roles and Account Management

A Windows Forms desktop application (C#, .NET 10) with a SQL Server database. Users register, log in, and each role gets its own screen. It was built for OOP2 Lab 09: Login, Registration, Roles and Security.

Features
Area	What it does
Registration	Full name, username, email, password, confirm password, and role (Customer or Owner). Red ErrorProvider icons show every wrong field. Duplicate usernames and emails are rejected.
Login	Checks the username and the hashed password with a parameterized query. After 3 wrong attempts the Login button is disabled. Pending and suspended accounts get a clear message.
Roles	Three roles: Admin, Owner and Customer. Each one opens its own dashboard.
Admin screen	Lists all users, with phone and destination for customers. It has a live search, a role filter, and Approve and Suspend buttons with a confirmation box. Pending rows are yellow and suspended rows are pink.
Customer screen	A customer sees and edits only his own name, phone number and destination. There is no list of other customers.
Owner screen	A welcome page with Log Out. Owner features can be added later.
Account status	Customers are Active straight away. Owners start as Pending and cannot log in until the Admin approves them.
Technology
C# on .NET 10 (net10.0-windows), Windows Forms
SQL Server (SQL Server Express) through Microsoft.Data.SqlClient 8.0.0
Visual Studio with the .NET desktop development workload
Project structure
Assignment/
├── Form1.cs            Login page
├── Form2.cs            Registration page (class Regipage)
├── Form3.cs            Admin dashboard (class AdminForm)
├── Form4.cs            Customer page (class CustomerForm)
├── Form5.cs            Owner dashboard (class OwnerForm)
├── Program.cs          Entry point, starts the Login page
├── SQLQuery1.sql       Creates the tables and the sample accounts
├── Models/
│   └── User.cs         Abstract User class + Admin, Owner, Customer
├── Data/
│   ├── DbHelper.cs             Connection string and small SQL helpers
│   ├── UserRepository.cs       Login, register, duplicate checks, admin list, status changes
│   └── CustomerRepository.cs   A customer's own phone and destination
└── Utils/
    ├── PasswordHasher.cs       SHA-256 hashing
    ├── Session.cs              Remembers who is logged in
    └── InputValidator.cs       Username, email and phone checks
Database

Database name: PRITOM. There are two tables.

Users is every login account.

Column	Type	Rules
UserId	INT IDENTITY	Primary key
FullName	NVARCHAR(100)	Required
Username	NVARCHAR(50)	Required, UNIQUE
PasswordHash	CHAR(64)	Required, SHA-256 hash (never the real password)
Email	NVARCHAR(100)	Required, UNIQUE
Role	NVARCHAR(20)	CHECK: Admin, Owner or Customer
Status	NVARCHAR(20)	CHECK: Active, Pending or Suspended; default Active

Customers is the personal information of a customer, one row per customer.

Column	Type	Rules
CustomerId	INT IDENTITY	Primary key
UserId	INT	UNIQUE, foreign key to Users(UserId), ON DELETE CASCADE
PhoneNumber	NVARCHAR(20)	Required, UNIQUE
Destination	NVARCHAR(100)	Required

Only customers have a row in Customers, so the Admin list uses a LEFT JOIN. This keeps the admin, the owners, and customers who have not saved their info yet in the list.

Setup and run
Install Visual Studio (with the .NET desktop development workload), the .NET 10 SDK, and SQL Server Express.
Create the database in SSMS or Visual Studio:
sql
CREATE DATABASE PRITOM;
Run SQLQuery1.sql. It creates Users and Customers and adds the sample accounts.

Warning: the script first drops any existing Users and Customers tables, so their data is lost.

Open Assignment/Assignment.slnx in Visual Studio. The NuGet package restores automatically.
Open Data/DbHelper.cs and check that the connection string matches your server. It is the only place it is written:
Data Source=DESKTOP-VTPP2CO\SQLEXPRESS;Initial Catalog=PRITOM;Integrated Security=True;TrustServerCertificate=True

Change DESKTOP-VTPP2CO\SQLEXPRESS to your own server name if it is different.

Press Start (F5).
Sample accounts

All sample accounts have the password 1234.

Username	Role	Status	What to expect
admin	Admin	Active	Opens the Admin screen
owner	Owner	Active	Opens the Owner screen
newowner	Owner	Pending	"Your account is waiting for Admin approval."
customer	Customer	Active	Opens the Customer screen, with saved info
banned	Customer	Suspended	"Your account has been suspended. Contact the Admin."
How it works

Login flow. The Login page validates the input, then UserRepository.Login looks for a user with that username and password hash. If one is found, an Admin, Owner or Customer object is created and stored in Session. The Login page then calls user.CreateDashboard(), shows that form, and hides itself. When the dashboard closes (Log Out button or the X), the session is cleared and the Login page returns with empty fields.

OOP design.

User is an abstract class with the shared data (UserId, FullName, Username, Email).
Admin, Owner and Customer inherit from User and each override Role and CreateDashboard().
CreateDashboard() is polymorphic: the same call opens AdminForm, OwnerForm or CustomerForm, depending on the real class of the object. There is no if-else chain on the role in the Login page.
The repositories keep every SQL command out of the forms, and DbHelper holds the connection string in one place.

Customer privacy. Every query in CustomerRepository takes the logged-in customer's UserId. A customer cannot read or change another customer's row.

Validation rules
Field	Rule
Full name	Required
Username	4 to 20 letters, digits or _
Email	Valid email format
Password	At least 6 characters; must match Confirm Password
Phone number	7 to 15 digits, with an optional + at the start
Role at registration	Only Customer or Owner (nobody can register as Admin)
Security
Password hashing: only the SHA-256 hash is stored. The real password is never saved or compared in plain text.
Parameterized queries: every SQL command uses @parameters, so typed text is never joined into the SQL. This protects against SQL injection (for example, a username like admin' -- is treated as plain text).
Role protection: the Admin account cannot be approved, suspended or changed from the Admin screen. The registration code also refuses any role other than Customer or Owner.
Password boxes hide what is typed.

Limits to be aware of. The hash has no salt, which is fine for coursework but not enough for a real system (use a salted, slow hash such as PBKDF2 or bcrypt there). The 3-attempt lockout lives in the running Login page, so restarting the program resets it.

Test checklist
Log in as admin, owner and customer. Each one opens a different screen.
Log in as newowner and banned. Each one is refused with a message.
Enter a wrong password 3 times. The Login button is disabled.
Register a new Customer. It is Active and can log in at once.
Register a new Owner. Login says it is waiting for approval. Log in as admin, select the owner, press Approve User, confirm, and the owner can now log in.
In the Admin screen, type in the search box and pick a role in the filter. The list changes. Press Show All Users to reset it.
Press Suspend User on a customer. That customer can no longer log in.
As customer, press Update, Delete, then Create. Only that customer's own info changes, and there is no list of other customers on the page.
Try to register a username or email that already exists. A red error icon appears.
Press Log Out on each screen. The Login page returns with empty fields.
Possible future work
Owner features (for example, managing the owner's own data)
Salted password hashing
Password reset and change password
Saving the connection string in a config file
