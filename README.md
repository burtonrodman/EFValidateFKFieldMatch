# Steps to Demonstrate Feature Request

```
starting in solution directory...

dotnet build
dotnet tool restore

cd EFValidateFKFieldMatch

dotnet ef migrations add InitialMigration
NOTE: no warning is displayed that FK field is misconfigured

dotnet ef database update
NOTE: exception occurs when applying migration
```