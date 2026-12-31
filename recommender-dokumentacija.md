# Recommendation system

AutoRent uses a hybrid recommender: content-based scores for customers with history, and popularity-based scores for new customers. The API endpoint is `GET /Recommendations`. The authenticated user id is taken from the JWT. The client cannot choose another user.

## Inputs

The service reads these stored signals for the current user:

- Category views from `RecommendationSignals` with type `CategoryView`
- Search texts from `RecommendationSignals` with type `Search`
- Favorite vehicles
- Reservations that are not cancelled
- Reviews left after a completed reservation

Vehicles with status `InService` are not recommended. Vehicles the user already saved as favorites, and vehicles on the user's open reservations (`Pending`, `Confirmed`, `Active`), are excluded from the result.

## Content-based scoring

A customer with any of the inputs above receives content-based recommendations.

Category scores:

- Each category view adds 3
- Each favorite adds 4 to the vehicle category
- Each non-cancelled reservation adds 5 to the vehicle category
- A review of 4 or 5 adds 4 to the vehicle category
- A review of 3 adds 1
- A review of 1 or 2 subtracts 2

A vehicle in a category with a positive score receives that score. If the vehicle is in the same daily-price band as the customer's average reserved or favorited price, it receives 2 more points. Price bands are:

- budget: below 60 EUR
- mid-range: from 60 EUR to below 100 EUR
- premium: 100 EUR and above

If the vehicle name, category name or description contains one of the customer's saved search texts, the vehicle receives 2 more points.

The explanation uses the strongest available reason, in this order:

- rentals: `Recommended because you often rent {category} vehicles`
- favorites: `Recommended because you saved {category} vehicles to favorites`
- category views: `Recommended because you often view {category} vehicles`
- high ratings: `Recommended because you rated {category} vehicles highly`
- price band: `Recommended because it is in your usual price range`
- search: `Recommended because it matches your search for {text}`

Up to five vehicles are returned, ordered by score and then by name. The `strategy` field is `ContentBased`.

If fewer than five content-based vehicles are available, the rest of the list is filled with popularity-based vehicles that were not already selected. Those filler items use the popularity explanation.

## Popularity-based scoring

A customer with no category views, no saved searches, no favorites, no non-cancelled reservations and no reviews is treated as a new user. The API then returns popular vehicles.

Popularity score for each vehicle:

- 2 points for each non-cancelled reservation
- 1 point for each favorite
- 3 points for the average review rating, or 0 if the vehicle has no reviews

Up to five vehicles are returned, ordered by score and then by name. The `strategy` field is `Popularity`. The explanation is `Popular with other customers`.

## Response

Each item contains the vehicle id, name, category, daily price, currency, status, primary image id, score, strategy and reason. Every recommendation includes a reason.
