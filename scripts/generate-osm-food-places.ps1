param(
    [string]$OutputPath = "C:\Users\user\Desktop\Restaurant\seed\food-places-osm.generated.json",
    [switch]$LimitCities
)

$ErrorActionPreference = "Stop"

$userAgent = "MazaCatalogImporter/1.0"
$timestamp = [DateTimeOffset]::UtcNow

$cities = @(
    @{ Name = "Dushanbe"; Query = "Dushanbe, Tajikistan" },
    @{ Name = "Khujand"; Query = "Khujand, Tajikistan" },
    @{ Name = "Bokhtar"; Query = "Bokhtar, Tajikistan" },
    @{ Name = "Kulob"; Query = "Kulob, Tajikistan" },
    @{ Name = "Hisor"; Query = "Hisor, Tajikistan" },
    @{ Name = "Panjakent"; Query = "Panjakent, Tajikistan" },
    @{ Name = "Istaravshan"; Query = "Istaravshan, Tajikistan" },
    @{ Name = "Isfara"; Query = "Isfara, Tajikistan" },
    @{ Name = "Konibodom"; Query = "Konibodom, Tajikistan" },
    @{ Name = "Tursunzoda"; Query = "Tursunzoda, Tajikistan" },
    @{ Name = "Khorugh"; Query = "Khorugh, Tajikistan" }
)

if ($LimitCities) {
    $cities = $cities | Select-Object -First 2
}

function Invoke-JsonRequest {
    param(
        [string]$Uri
    )

    $attempt = 0
    while ($true) {
        try {
            return Invoke-RestMethod -Uri $Uri -Headers @{ "User-Agent" = $userAgent }
        }
        catch {
            $attempt++
            $statusCode = $null
            if ($_.Exception.Response) {
                $statusCode = [int]$_.Exception.Response.StatusCode
            }

            if ($attempt -ge 4 -or ($statusCode -ne 429 -and $statusCode -ne 503)) {
                throw
            }

            Start-Sleep -Seconds (5 * $attempt)
        }
    }
}

function Sanitize-Text {
    param(
        [string]$Value
    )

    if ([string]::IsNullOrWhiteSpace($Value)) {
        return $null
    }

    $sanitized = [regex]::Replace($Value, "[\x00-\x1F\x7F-\x9F]", " ")
    $sanitized = [regex]::Replace($sanitized, "\s+", " ").Trim()
    return $sanitized
}

function Get-CityBounds {
    param(
        [string]$Query
    )

    $url = "https://nominatim.openstreetmap.org/search?q=$([uri]::EscapeDataString($Query))&format=jsonv2&limit=1"
    $response = Invoke-JsonRequest -Uri $url

    if (-not $response -or $response.Count -eq 0) {
        throw "No geocoding result for $Query"
    }

    $item = $response[0]
    return @{
        South = [double]$item.boundingbox[0]
        North = [double]$item.boundingbox[1]
        West = [double]$item.boundingbox[2]
        East = [double]$item.boundingbox[3]
    }
}

function Get-OverpassElements {
    param(
        [hashtable]$Bounds
    )

    $south = [string]::Format([Globalization.CultureInfo]::InvariantCulture, "{0}", $Bounds.South)
    $west = [string]::Format([Globalization.CultureInfo]::InvariantCulture, "{0}", $Bounds.West)
    $north = [string]::Format([Globalization.CultureInfo]::InvariantCulture, "{0}", $Bounds.North)
    $east = [string]::Format([Globalization.CultureInfo]::InvariantCulture, "{0}", $Bounds.East)
    $bbox = "$south,$west,$north,$east"

    $query = @"
[out:json][timeout:120];
(
  node["amenity"~"restaurant|cafe|bar|fast_food|pub|food_court|ice_cream"]["name"]($bbox);
  way["amenity"~"restaurant|cafe|bar|fast_food|pub|food_court|ice_cream"]["name"]($bbox);
  relation["amenity"~"restaurant|cafe|bar|fast_food|pub|food_court|ice_cream"]["name"]($bbox);
  node["shop"~"bakery|pastry|confectionery"]["name"]($bbox);
  way["shop"~"bakery|pastry|confectionery"]["name"]($bbox);
  relation["shop"~"bakery|pastry|confectionery"]["name"]($bbox);
);
out center tags;
"@

    $url = "https://overpass-api.de/api/interpreter?data=$([uri]::EscapeDataString($query))"
    $response = Invoke-JsonRequest -Uri $url
    return @($response.elements)
}

function Get-TagValue {
    param(
        $Tags,
        [string[]]$Keys
    )

    if (-not $Tags) {
        return $null
    }

    foreach ($key in $Keys) {
        if ($Tags.PSObject.Properties.Name -contains $key) {
            $value = $Tags.$key
            if (-not [string]::IsNullOrWhiteSpace($value)) {
                return Sanitize-Text -Value $value
            }
        }
    }

    return $null
}

function First-NonEmpty {
    param(
        [string[]]$Values
    )

    foreach ($value in $Values) {
        if (-not [string]::IsNullOrWhiteSpace($value)) {
            return Sanitize-Text -Value $value
        }
    }

    return $null
}

function Slugify {
    param(
        [string]$Value
    )

    $slug = $Value.ToLowerInvariant()
    $slug = [regex]::Replace($slug, "[^a-z0-9\s-]", "")
    $slug = [regex]::Replace($slug, "\s+", "-")
    $slug = [regex]::Replace($slug, "-+", "-").Trim("-")

    if ([string]::IsNullOrWhiteSpace($slug)) {
        return "venue-" + [guid]::NewGuid().ToString("N").Substring(0, 12)
    }

    return $slug
}

function Get-VenueType {
    param(
        $Tags
    )

    $amenity = Get-TagValue -Tags $Tags -Keys @("amenity")
    $shop = Get-TagValue -Tags $Tags -Keys @("shop")
    $name = (First-NonEmpty @(
        (Get-TagValue -Tags $Tags -Keys @("name:en")),
        (Get-TagValue -Tags $Tags -Keys @("name"))
    ))

    if (-not $name) {
        $name = ""
    }

    $normalizedName = $name.ToLowerInvariant()

    if ($shop -in @("bakery", "pastry", "confectionery")) {
        return "dessert shop"
    }

    switch ($amenity) {
        "bar" { return "bar" }
        "pub" { return "bar" }
        "fast_food" { return "fast food" }
        "food_court" { return "fast food" }
        "ice_cream" { return "dessert shop" }
        "cafe" {
            if ($normalizedName.Contains("coffee") -or $normalizedName.Contains("espresso") -or $normalizedName.Contains("segafredo")) {
                return "coffee shop"
            }

            return "cafe"
        }
        default {
            if ($normalizedName.Contains("tea") -or $normalizedName.Contains("choy") -or $normalizedName.Contains("choi")) {
                return "tea house"
            }

            return "restaurant"
        }
    }
}

function Get-CuisineCategory {
    param(
        $Tags,
        [string]$VenueType
    )

    $cuisine = Get-TagValue -Tags $Tags -Keys @("cuisine")
    $name = First-NonEmpty @(
        (Get-TagValue -Tags $Tags -Keys @("name:en")),
        (Get-TagValue -Tags $Tags -Keys @("name"))
    )

    $cuisineValue = if ($cuisine) { $cuisine } else { "" }
    $nameValue = if ($name) { $name } else { "" }
    $combined = (($cuisineValue + " " + $nameValue).Trim()).ToLowerInvariant()

    if ($combined.Contains("fish") -or $combined.Contains("seafood")) { return "Fish restaurants" }
    if ($combined.Contains("chinese") -or $combined.Contains("lanzhou")) { return "Chinese cuisine" }
    if ($combined.Contains("japanese") -or $combined.Contains("sushi") -or $combined.Contains("roll")) { return "Japanese cuisine / sushi" }
    if ($combined.Contains("korean")) { return "Korean cuisine" }
    if ($combined.Contains("turkish") -or $combined.Contains("doner") -or $combined.Contains("kebab")) { return "Turkish cuisine" }
    if ($combined.Contains("indian")) { return "Indian cuisine" }
    if ($combined.Contains("uzbek")) { return "Uzbek cuisine" }
    if ($combined.Contains("tajik") -or $combined.Contains("osh") -or $combined.Contains("plov")) { return "Tajik cuisine" }
    if ($combined.Contains("asian") -or $combined.Contains("in asia")) { return "Asian cuisine" }
    if ($combined.Contains("pizza") -or $combined.Contains("pizzeria")) { return "Pizza" }
    if ($combined.Contains("coffee") -or $VenueType -eq "coffee shop") { return "Coffee shops" }
    if ($combined.Contains("dessert") -or $combined.Contains("bakery") -or $VenueType -eq "dessert shop") { return "Desserts / pastry" }
    if ($combined.Contains("grill") -or $combined.Contains("steak")) { return "Steaks / grill" }
    if ($VenueType -eq "bar") { return "Bar" }
    if ($VenueType -eq "cafe") { return "Cafe" }
    if ($VenueType -eq "fast food") { return "Fast food" }
    if ($VenueType -eq "tea house") { return "Choyhona / tea house" }

    return "European cuisine"
}

function Build-Address {
    param(
        $Tags,
        [string]$City,
        [double]$Latitude,
        [double]$Longitude
    )

    $full = Get-TagValue -Tags $Tags -Keys @("addr:full")
    if ($full) {
        return $full
    }

    $street = Get-TagValue -Tags $Tags -Keys @("addr:street", "addr:place")
    $number = Get-TagValue -Tags $Tags -Keys @("addr:housenumber")

    if ($street -and $number) {
        return "$street $number"
    }

    if ($street) {
        return "$street, $City"
    }

    $suburb = Get-TagValue -Tags $Tags -Keys @("addr:suburb", "addr:district", "addr:neighbourhood")
    if ($suburb) {
        return "$suburb, $City"
    }

    $point = [string]::Format(
        [Globalization.CultureInfo]::InvariantCulture,
        "{0:F6}, {1:F6}",
        $Latitude,
        $Longitude)

    return "Coordinates only: $point"
}

function Build-MenuCategoryHints {
    param(
        [string]$CuisineCategory,
        [string]$VenueType
    )

    switch ($CuisineCategory) {
        "Asian cuisine" { return @("Noodles", "Rice", "Soups", "Tea") }
        "Chinese cuisine" { return @("Noodles", "Rice", "Soups", "Dumplings", "Tea") }
        "Japanese cuisine / sushi" { return @("Rolls", "Nigiri", "Sushi sets", "Soups", "Drinks") }
        "Turkish cuisine" { return @("Kebab", "Doner", "Pide", "Soups", "Desserts") }
        "Fish restaurants" { return @("Fish", "Seafood", "Salads", "Soups", "Drinks") }
        "Steaks / grill" { return @("Steaks", "Grill", "Salads", "Sides", "Drinks") }
        "Coffee shops" { return @("Coffee", "Tea", "Pastry", "Desserts", "Snacks") }
        "Desserts / pastry" { return @("Cakes", "Pastry", "Desserts", "Tea", "Coffee") }
        "Bar" { return @("Cocktails", "Wine", "Beer", "Snacks") }
        "Fast food" { return @("Burgers", "Wraps", "Fries", "Drinks") }
        "Choyhona / tea house" { return @("Tea", "Plov", "Grill", "Salads", "Desserts") }
        default {
            switch ($VenueType) {
                "bar" { return @("Cocktails", "Wine", "Beer", "Snacks") }
                "coffee shop" { return @("Coffee", "Tea", "Pastry", "Desserts", "Snacks") }
                "dessert shop" { return @("Cakes", "Pastry", "Desserts", "Tea", "Coffee") }
                "fast food" { return @("Burgers", "Wraps", "Fries", "Drinks") }
                default { return @("Mains", "Salads", "Soups", "Desserts", "Drinks") }
            }
        }
    }
}

function Build-MoodTags {
    param(
        [string]$VenueType,
        [string]$CuisineCategory,
        [string]$Name
    )

    $tags = New-Object "System.Collections.Generic.HashSet[string]" ([System.StringComparer]::OrdinalIgnoreCase)

    switch ($VenueType) {
        "bar" {
            $null = $tags.Add("late-night")
            $null = $tags.Add("casual")
        }
        "cafe" {
            $null = $tags.Add("casual")
            $null = $tags.Add("afternoon")
        }
        "coffee shop" {
            $null = $tags.Add("quiet")
            $null = $tags.Add("afternoon")
        }
        "tea house" {
            $null = $tags.Add("family")
            $null = $tags.Add("tea")
        }
        "dessert shop" {
            $null = $tags.Add("dessert")
            $null = $tags.Add("afternoon")
        }
        "fast food" {
            $null = $tags.Add("quick")
        }
    }

    $lowerName = if ($Name) { $Name.ToLowerInvariant() } else { "" }
    if ($CuisineCategory -eq "Premium restaurants" -or
        $lowerName.Contains("hilton") -or
        $lowerName.Contains("hyatt") -or
        $lowerName.Contains("serena")) {
        $null = $tags.Add("premium")
        $null = $tags.Add("business")
    }

    return @($tags)
}

function New-VenueRecord {
    param(
        $Element,
        [string]$City
    )

    $tags = $Element.tags
    $name = First-NonEmpty @(
        (Get-TagValue -Tags $tags -Keys @("name:en")),
        (Get-TagValue -Tags $tags -Keys @("name")),
        (Get-TagValue -Tags $tags -Keys @("brand"))
    )

    if ([string]::IsNullOrWhiteSpace($name)) {
        return $null
    }

    $latitude = 0.0
    $longitude = 0.0

    if ($null -ne $Element.lat -and $null -ne $Element.lon) {
        $latitude = [double]$Element.lat
        $longitude = [double]$Element.lon
    }
    elseif ($null -ne $Element.center) {
        $latitude = [double]$Element.center.lat
        $longitude = [double]$Element.center.lon
    }

    $venueType = Get-VenueType -Tags $tags
    $cuisineCategory = Get-CuisineCategory -Tags $tags -VenueType $venueType
    $district = Get-TagValue -Tags $tags -Keys @("addr:suburb", "addr:district", "addr:neighbourhood", "is_in:suburb")
    $website = Get-TagValue -Tags $tags -Keys @("website", "contact:website", "url")
    $instagram = Get-TagValue -Tags $tags -Keys @("contact:instagram", "instagram")
    $phone = Get-TagValue -Tags $tags -Keys @("phone", "contact:phone")
    $openingHours = Get-TagValue -Tags $tags -Keys @("opening_hours")

    $sourceUrls = New-Object "System.Collections.Generic.List[string]"
    $sourceUrls.Add("https://www.openstreetmap.org/$($Element.type)/$($Element.id)")
    if ($website) {
        $sourceUrls.Add($website)
    }
    if ($instagram) {
        $sourceUrls.Add($instagram)
    }

    $address = Build-Address -Tags $tags -City $City -Latitude $latitude -Longitude $longitude
    $menuHints = Build-MenuCategoryHints -CuisineCategory $cuisineCategory -VenueType $venueType
    $moodTags = Build-MoodTags -VenueType $venueType -CuisineCategory $cuisineCategory -Name $name

    $isVerified = (-not $address.StartsWith("Coordinates only:")) -and ($phone -or $website -or $openingHours)
    $sourceQuality = if ($isVerified) { "verified" } else { "partial" }

    $latText = [string]::Format([Globalization.CultureInfo]::InvariantCulture, "{0}", $latitude)
    $lonText = [string]::Format([Globalization.CultureInfo]::InvariantCulture, "{0}", $longitude)
    $googleMapsUrl = "https://www.google.com/maps/search/?api=1&query=$latText,$lonText"

    return [ordered]@{
        id = [guid]::NewGuid().ToString()
        name = $name
        slug = Slugify "$name $City"
        venueType = $venueType
        cuisineCategory = $cuisineCategory
        city = $City
        address = $address
        district = $district
        phone = $phone
        whatsApp = $phone
        telegram = $null
        instagramUrl = $instagram
        websiteUrl = $website
        googleMapsUrl = $googleMapsUrl
        rating = 0
        reviewsCount = 0
        openingHours = $openingHours
        hasDelivery = $false
        hasPickup = $false
        imageUrl = $null
        latitude = [Math]::Round($latitude, 6)
        longitude = [Math]::Round($longitude, 6)
        sourceUrls = @($sourceUrls | Select-Object -Unique)
        dataStatus = "needs_manual_review"
        sourceQuality = $sourceQuality
        reviewNeeded = $true
        moodTags = @($moodTags)
        menuCategoryHints = @($menuHints)
        lastCheckedAt = $timestamp.ToString("O")
        menu = @()
    }
}

$allRestaurants = New-Object "System.Collections.Generic.List[object]"
$seen = New-Object "System.Collections.Generic.HashSet[string]" ([System.StringComparer]::OrdinalIgnoreCase)

foreach ($city in $cities) {
    Write-Host "Collecting $($city.Name)..."
    $bounds = Get-CityBounds -Query $city.Query
    $elements = Get-OverpassElements -Bounds $bounds

    foreach ($element in $elements) {
        $record = New-VenueRecord -Element $element -City $city.Name
        if (-not $record) {
            continue
        }

        $dedupeKey = "{0}|{1}|{2}" -f $record.name, $record.city, $record.address
        if ($seen.Add($dedupeKey)) {
            $allRestaurants.Add($record)
        }
    }
}

$document = [ordered]@{
    categories = @()
    cities = @()
    venueTypes = @()
    restaurants = @($allRestaurants | Sort-Object city, name)
}

New-Item -ItemType Directory -Force -Path ([System.IO.Path]::GetDirectoryName($OutputPath)) | Out-Null
$document | ConvertTo-Json -Depth 10 | Set-Content -Path $OutputPath -Encoding UTF8

$grouped = $allRestaurants | Group-Object city | Sort-Object Name
$stats = $grouped | ForEach-Object { "{0}: {1}" -f $_.Name, $_.Count }

Write-Host "Generated $($allRestaurants.Count) venues"
Write-Host ($stats -join "; ")
