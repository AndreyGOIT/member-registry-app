# Member Registry Application

Simple NoSQL member registry application built with C# and MongoDB.

## Features

- Create member
- Read members
- Update member
- Delete member

## Technologies

- C#
- .NET 8
- MongoDB
- MongoDB.Driver
- VS Code

## Database

The application uses a local MongoDB database running on:

mongodb://localhost:27017

Database name:
memberdb

Collection name:
members

## Run

Start MongoDB:

```bash
brew services start mongodb-community@7.0
```

Run application:

```bash
dotnet run
```

## MongoDB Backup

The project includes a MongoDB database backup in the folder:

mongodb-backup/

The database can be restored using MongoDB Database Tools.
