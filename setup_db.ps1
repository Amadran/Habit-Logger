$server = "localhost"
$adminDb = "postgres"
$targetDb = "habits"
$user = "postgres"

# Check if DB exists
$exists = psql -U $user -d $adminDb -tAc "SELECT 1 FROM pg_database WHERE datname = '$targetDb'"

if ($exists -ne "1") {
    psql -U $user -d $adminDb -c "CREATE DATABASE $targetDb"
}

# Create tables
psql -U $user -d $targetDb -f ".\setup_tables.sql"