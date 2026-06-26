param(
    [string]$ApiBaseUrl = "http://localhost:5253/api/v1",
    [string]$SeedPath = "C:\Users\user\Desktop\Restaurant\seed\food-places-osm.generated.json",
    [int]$ChunkSize = 50,
    [switch]$OverwriteExisting
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path $SeedPath)) {
    throw "Seed file not found: $SeedPath"
}

$document = Get-Content $SeedPath -Raw | ConvertFrom-Json
$restaurants = @($document.restaurants)

if ($restaurants.Count -eq 0) {
    throw "No restaurants found in $SeedPath"
}

function Convert-ToImportRestaurant {
    param(
        $Restaurant
    )

    function Clean-Value {
        param(
            [string]$Value
        )

        if ([string]::IsNullOrWhiteSpace($Value)) {
            return $null
        }

        $cleaned = [regex]::Replace($Value, "[\x00-\x1F\x7F-\x9F]", " ")
        $cleaned = [regex]::Replace($cleaned, "\s+", " ").Trim()
        return $cleaned
    }

    return [ordered]@{
        id = $Restaurant.id
        name = Clean-Value $Restaurant.name
        slug = Clean-Value $Restaurant.slug
        venueType = Clean-Value $Restaurant.venueType
        cuisineCategory = Clean-Value $Restaurant.cuisineCategory
        city = Clean-Value $Restaurant.city
        address = Clean-Value $Restaurant.address
        district = Clean-Value $Restaurant.district
        phone = Clean-Value $Restaurant.phone
        whatsApp = Clean-Value $Restaurant.whatsApp
        telegram = Clean-Value $Restaurant.telegram
        instagramUrl = Clean-Value $Restaurant.instagramUrl
        websiteUrl = Clean-Value $Restaurant.websiteUrl
        googleMapsUrl = Clean-Value $Restaurant.googleMapsUrl
        rating = $Restaurant.rating
        reviewsCount = $Restaurant.reviewsCount
        openingHours = Clean-Value $Restaurant.openingHours
        hasDelivery = $Restaurant.hasDelivery
        hasPickup = $Restaurant.hasPickup
        imageUrl = Clean-Value $Restaurant.imageUrl
        latitude = $Restaurant.latitude
        longitude = $Restaurant.longitude
        sourceUrls = @($Restaurant.sourceUrls | ForEach-Object { Clean-Value $_ } | Where-Object { $_ })
        dataStatus = Clean-Value $Restaurant.dataStatus
        sourceQuality = Clean-Value $Restaurant.sourceQuality
        reviewNeeded = $Restaurant.reviewNeeded
        moodTags = @($Restaurant.moodTags | ForEach-Object { Clean-Value $_ } | Where-Object { $_ })
        menuCategoryHints = @($Restaurant.menuCategoryHints | ForEach-Object { Clean-Value $_ } | Where-Object { $_ })
        lastCheckedAt = $Restaurant.lastCheckedAt
        menu = @($Restaurant.menu)
    }
}

$totalImportedRestaurants = 0
$totalImportedMenuItems = 0
$totalUpdatedRestaurants = 0
$totalFlaggedForReview = 0
$seenSlugs = New-Object "System.Collections.Generic.HashSet[string]" ([System.StringComparer]::OrdinalIgnoreCase)

function Get-UniqueSlug {
    param(
        [string]$Slug,
        [string]$FallbackName,
        [string]$City,
        [string]$Id
    )

    $baseSlug = $Slug
    if ([string]::IsNullOrWhiteSpace($baseSlug)) {
        $namePart = if ($FallbackName) { $FallbackName } else { "" }
        $cityPart = if ($City) { $City } else { "" }
        $baseSlug = ($namePart + " " + $cityPart).ToLowerInvariant()
        $baseSlug = [regex]::Replace($baseSlug, "[^a-z0-9\s-]", "")
        $baseSlug = [regex]::Replace($baseSlug, "\s+", "-")
        $baseSlug = [regex]::Replace($baseSlug, "-+", "-").Trim("-")
    }

    if ([string]::IsNullOrWhiteSpace($baseSlug)) {
        $baseSlug = "venue"
    }

    $candidate = $baseSlug
    $suffix = if ($Id) { $Id.Substring(0, [Math]::Min(8, $Id.Length)) } else { [guid]::NewGuid().ToString("N").Substring(0, 8) }

    if ($seenSlugs.Add($candidate)) {
        return $candidate
    }

    $candidate = "$baseSlug-$suffix"
    $counter = 2
    while (-not $seenSlugs.Add($candidate)) {
        $candidate = "$baseSlug-$suffix-$counter"
        $counter++
    }

    return $candidate
}

for ($index = 0; $index -lt $restaurants.Count; $index += $ChunkSize) {
    $chunk = @($restaurants | Select-Object -Skip $index -First $ChunkSize)
    $chunkDocument = [ordered]@{
        categories = @()
        cities = @()
        venueTypes = @()
        restaurants = @($chunk | ForEach-Object {
            $mapped = Convert-ToImportRestaurant -Restaurant $_
            $mapped.slug = Get-UniqueSlug -Slug $mapped.slug -FallbackName $mapped.name -City $mapped.city -Id $mapped.id
            $mapped
        })
    }

    $innerJson = $chunkDocument | ConvertTo-Json -Depth 10 -Compress
    $payload = '{"json":' + (ConvertTo-Json -Compress $innerJson) + ',"overwriteExisting":' + ($OverwriteExisting.IsPresent.ToString().ToLowerInvariant()) + '}'
    $payloadBytes = [System.Text.Encoding]::UTF8.GetBytes($payload)
    $result = Invoke-RestMethod -Uri "$ApiBaseUrl/import/restaurants/json" -Method Post -ContentType "application/json; charset=utf-8" -Body $payloadBytes

    $totalImportedRestaurants += $result.importedRestaurants
    $totalImportedMenuItems += $result.importedMenuItems
    $totalUpdatedRestaurants += $result.updatedRestaurants
    $totalFlaggedForReview += $result.flaggedForReview

    Write-Host ("Imported chunk {0}-{1} of {2}. Added restaurants: {3}" -f ($index + 1), ($index + $chunk.Count), $restaurants.Count, $result.importedRestaurants)
}

[ordered]@{
    importedRestaurants = $totalImportedRestaurants
    importedMenuItems = $totalImportedMenuItems
    updatedRestaurants = $totalUpdatedRestaurants
    flaggedForReview = $totalFlaggedForReview
    totalSeedRestaurants = $restaurants.Count
} | ConvertTo-Json -Depth 4
