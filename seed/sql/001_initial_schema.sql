create extension if not exists pgcrypto;
create extension if not exists postgis;
create extension if not exists pg_trgm;

create table if not exists users (
  id uuid primary key default gen_random_uuid(),
  phone_number varchar(32) not null unique,
  email varchar(256),
  display_name varchar(128) not null,
  avatar_url text,
  preferred_language varchar(8) not null default 'ru',
  is_phone_verified boolean not null default false,
  is_expert boolean not null default false,
  ramadan_mode_enabled boolean not null default false,
  is_blocked boolean not null default false,
  created_at_utc timestamptz not null default now(),
  updated_at_utc timestamptz,
  deleted_at_utc timestamptz,
  is_deleted boolean not null default false
);

create table if not exists roles (
  id uuid primary key default gen_random_uuid(),
  code varchar(64) not null unique,
  name varchar(128) not null,
  description text not null default '',
  created_at_utc timestamptz not null default now(),
  updated_at_utc timestamptz,
  deleted_at_utc timestamptz,
  is_deleted boolean not null default false
);

create table if not exists user_roles (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null references users(id),
  role_id uuid not null references roles(id),
  venue_id uuid,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists user_auth_methods (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null references users(id),
  provider int not null,
  provider_subject varchar(256) not null,
  is_primary boolean not null default false,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists refresh_tokens (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null references users(id),
  token_hash varchar(256) not null unique,
  device_id varchar(128) not null,
  expires_at_utc timestamptz not null,
  revoked_at_utc timestamptz,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists user_preferences (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null unique references users(id),
  halal_only boolean not null default false,
  show_alcohol_venues boolean not null default true,
  needs_prayer_room boolean not null default false,
  favorite_cuisine_codes text[] not null default '{}',
  dietary_tags text[] not null default '{}',
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists cities (
  id uuid primary key default gen_random_uuid(),
  code varchar(32) not null unique,
  name_ru varchar(128) not null,
  name_tg varchar(128) not null,
  name_en varchar(128) not null,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists districts (
  id uuid primary key default gen_random_uuid(),
  city_id uuid not null references cities(id),
  code varchar(32) not null unique,
  name_ru varchar(128) not null,
  name_tg varchar(128) not null,
  name_en varchar(128) not null,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists venue_categories (
  id uuid primary key default gen_random_uuid(),
  code varchar(32) not null unique,
  name_ru varchar(128) not null,
  name_tg varchar(128) not null,
  name_en varchar(128) not null,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists cuisines (
  id uuid primary key default gen_random_uuid(),
  code varchar(32) not null unique,
  name_ru varchar(128) not null,
  name_tg varchar(128) not null,
  name_en varchar(128) not null,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists features (
  id uuid primary key default gen_random_uuid(),
  code varchar(32) not null unique,
  name_ru varchar(128) not null,
  name_tg varchar(128) not null,
  name_en varchar(128) not null,
  feature_group varchar(64) not null,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists dishes (
  id uuid primary key default gen_random_uuid(),
  code varchar(32) not null unique,
  name_ru varchar(128) not null,
  name_tg varchar(128) not null,
  name_en varchar(128) not null,
  search_keywords text not null default '',
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists venues (
  id uuid primary key default gen_random_uuid(),
  category_id uuid not null references venue_categories(id),
  city_id uuid not null references cities(id),
  district_id uuid not null references districts(id),
  slug varchar(160) not null unique,
  name varchar(256) not null,
  short_description text not null default '',
  description text not null default '',
  kind int not null,
  verification_status int not null default 0,
  address_country varchar(64) not null default 'Tajikistan',
  address_city varchar(128) not null,
  address_district varchar(128) not null,
  address_street varchar(128) not null,
  address_building varchar(64) not null,
  latitude double precision not null,
  longitude double precision not null,
  geo geography(point,4326) generated always as (st_setsrid(st_makepoint(longitude, latitude), 4326)::geography) stored,
  phone_number varchar(32) not null,
  price_level_min numeric(12,2) not null default 0,
  price_level_max numeric(12,2) not null default 0,
  halal_certified boolean not null default false,
  serves_alcohol boolean not null default false,
  has_prayer_room boolean not null default false,
  supports_ramadan_mode boolean not null default false,
  supports_migrant_gift_orders boolean not null default false,
  has_delivery boolean not null default false,
  capacity int not null default 0,
  average_rating numeric(4,2) not null default 0,
  honesty_score numeric(4,2) not null default 0,
  review_count int not null default 0,
  favorite_count int not null default 0,
  created_at_utc timestamptz not null default now(),
  updated_at_utc timestamptz,
  deleted_at_utc timestamptz,
  is_deleted boolean not null default false
);

create index if not exists idx_venues_search_name on venues using gin (name gin_trgm_ops);
create index if not exists idx_venues_geo on venues using gist (geo);
create index if not exists idx_venues_rating on venues (average_rating desc);

create table if not exists venue_cuisines (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  cuisine_id uuid not null references cuisines(id),
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists venue_features (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  feature_id uuid not null references features(id),
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists venue_hours (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  day_of_week int not null,
  opens_at time not null,
  closes_at time not null,
  is_closed boolean not null default false,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists venue_media (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  kind int not null,
  url text not null,
  is_primary boolean not null default false,
  sort_order int not null default 0,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists menu_categories (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  name varchar(128) not null,
  sort_order int not null default 0,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists menu_items (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  menu_category_id uuid not null references menu_categories(id),
  dish_id uuid references dishes(id),
  name varchar(160) not null,
  description text not null default '',
  price numeric(12,2) not null,
  currency varchar(8) not null default 'TJS',
  previous_price numeric(12,2),
  is_available boolean not null default true,
  photo_url text,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists reviews (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  user_id uuid not null references users(id),
  title varchar(160) not null,
  text text not null,
  food_rating numeric(3,2) not null,
  service_rating numeric(3,2) not null,
  atmosphere_rating numeric(3,2) not null,
  price_rating numeric(3,2) not null,
  cleanliness_rating numeric(3,2) not null,
  is_verified_visit boolean not null default false,
  receipt_verified boolean not null default false,
  qr_verified boolean not null default false,
  fraud_score numeric(4,2) not null default 0,
  language_code varchar(8) not null default 'ru',
  created_at_utc timestamptz not null default now(),
  updated_at_utc timestamptz,
  deleted_at_utc timestamptz,
  is_deleted boolean not null default false
);

create index if not exists idx_reviews_text_trgm on reviews using gin (text gin_trgm_ops);

create table if not exists review_media (
  id uuid primary key default gen_random_uuid(),
  review_id uuid not null references reviews(id),
  kind int not null,
  url text not null,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists review_likes (
  id uuid primary key default gen_random_uuid(),
  review_id uuid not null references reviews(id),
  user_id uuid not null references users(id),
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists review_replies (
  id uuid primary key default gen_random_uuid(),
  review_id uuid not null references reviews(id),
  user_id uuid not null references users(id),
  text text not null,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists review_reports (
  id uuid primary key default gen_random_uuid(),
  review_id uuid not null references reviews(id),
  reporter_user_id uuid not null references users(id),
  reason text not null,
  status int not null default 0,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists review_tags (
  id uuid primary key default gen_random_uuid(),
  review_id uuid not null references reviews(id),
  code varchar(32) not null,
  name_ru varchar(128) not null,
  name_tg varchar(128) not null,
  name_en varchar(128) not null,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists dish_ratings (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  dish_id uuid not null references dishes(id),
  user_id uuid not null references users(id),
  rating numeric(3,2) not null,
  comment text not null default '',
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists bookings (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  user_id uuid not null references users(id),
  booking_at_utc timestamptz not null,
  party_size int not null,
  status int not null default 0,
  contact_name varchar(128) not null,
  contact_phone varchar(32) not null,
  special_request text,
  created_at_utc timestamptz not null default now(),
  updated_at_utc timestamptz,
  deleted_at_utc timestamptz,
  is_deleted boolean not null default false
);

create table if not exists banquet_requests (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  user_id uuid not null references users(id),
  event_date date not null,
  guests_count int not null,
  budget numeric(12,2) not null,
  needs_musicians boolean not null default false,
  needs_decor boolean not null default false,
  needs_tamada boolean not null default false,
  needs_parking boolean not null default false,
  status int not null default 0,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists orders (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  user_id uuid not null references users(id),
  delivery_address_json jsonb not null default '{}'::jsonb,
  status int not null default 0,
  total_amount numeric(12,2) not null,
  currency varchar(8) not null default 'TJS',
  created_at_utc timestamptz not null default now(),
  updated_at_utc timestamptz,
  is_deleted boolean not null default false
);

create table if not exists order_items (
  id uuid primary key default gen_random_uuid(),
  order_id uuid not null references orders(id),
  menu_item_id uuid not null references menu_items(id),
  quantity int not null,
  unit_price numeric(12,2) not null,
  total_price numeric(12,2) not null,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists favorites (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null references users(id),
  venue_id uuid not null references venues(id),
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists visits (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null references users(id),
  venue_id uuid not null references venues(id),
  visited_at_utc timestamptz not null,
  is_verified boolean not null default false,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists promotions (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  title varchar(160) not null,
  description text not null default '',
  starts_at_utc timestamptz not null,
  ends_at_utc timestamptz not null,
  is_published boolean not null default false,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists promo_codes (
  id uuid primary key default gen_random_uuid(),
  promotion_id uuid not null references promotions(id),
  code varchar(64) not null unique,
  discount_amount numeric(12,2) not null default 0,
  discount_percent numeric(5,2),
  max_uses int not null default 0,
  used_count int not null default 0,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists loyalty_accounts (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null unique references users(id),
  balance_points numeric(12,2) not null default 0,
  lifetime_points numeric(12,2) not null default 0,
  cashback_rate numeric(5,2) not null default 0,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists point_transactions (
  id uuid primary key default gen_random_uuid(),
  loyalty_account_id uuid not null references loyalty_accounts(id),
  amount numeric(12,2) not null,
  type varchar(32) not null,
  description text not null default '',
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists gift_certificates (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  purchased_by_user_id uuid not null references users(id),
  redeemed_by_user_id uuid references users(id),
  code varchar(64) not null unique,
  amount numeric(12,2) not null,
  expires_at_utc timestamptz not null,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists collections (
  id uuid primary key default gen_random_uuid(),
  created_by_user_id uuid not null references users(id),
  title varchar(160) not null,
  description text not null default '',
  is_public boolean not null default true,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists collection_items (
  id uuid primary key default gen_random_uuid(),
  collection_id uuid not null references collections(id),
  venue_id uuid not null references venues(id),
  sort_order int not null default 0,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists voting_rooms (
  id uuid primary key default gen_random_uuid(),
  created_by_user_id uuid not null references users(id),
  access_code varchar(32) not null unique,
  title varchar(160) not null,
  expires_at_utc timestamptz not null,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists voting_candidates (
  id uuid primary key default gen_random_uuid(),
  voting_room_id uuid not null references voting_rooms(id),
  venue_id uuid not null references venues(id),
  sort_order int not null default 0,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists votes (
  id uuid primary key default gen_random_uuid(),
  voting_room_id uuid not null references voting_rooms(id),
  voting_candidate_id uuid not null references voting_candidates(id),
  user_id uuid not null references users(id),
  is_like boolean not null default true,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists follows (
  id uuid primary key default gen_random_uuid(),
  follower_user_id uuid not null references users(id),
  following_user_id uuid not null references users(id),
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists badges (
  id uuid primary key default gen_random_uuid(),
  code varchar(32) not null unique,
  name varchar(128) not null,
  description text not null default '',
  icon_url text not null default '',
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists user_badges (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null references users(id),
  badge_id uuid not null references badges(id),
  awarded_at_utc timestamptz not null,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists gastro_passport (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null unique references users(id),
  stamps_count int not null default 0,
  completed_routes int not null default 0,
  completion_percent numeric(5,2) not null default 0,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists venue_staff (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  user_id uuid not null references users(id),
  position varchar(128) not null,
  can_manage_bookings boolean not null default false,
  can_manage_menu boolean not null default false,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists subscriptions (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null references users(id),
  venue_id uuid references venues(id),
  plan_code varchar(64) not null,
  starts_at_utc timestamptz not null,
  ends_at_utc timestamptz not null,
  auto_renew boolean not null default false,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists promotion_campaigns (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  name varchar(160) not null,
  budget numeric(12,2) not null,
  starts_at_utc timestamptz not null,
  ends_at_utc timestamptz not null,
  goal text not null default '',
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists payments (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null references users(id),
  booking_id uuid references bookings(id),
  order_id uuid references orders(id),
  banquet_request_id uuid references banquet_requests(id),
  amount numeric(12,2) not null,
  currency varchar(8) not null default 'TJS',
  provider varchar(64) not null,
  provider_reference varchar(128) not null,
  status int not null default 0,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists vacancies (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  title varchar(160) not null,
  description text not null default '',
  salary_from numeric(12,2) not null,
  salary_to numeric(12,2) not null,
  is_published boolean not null default false,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists venue_stats_daily (
  id uuid primary key default gen_random_uuid(),
  venue_id uuid not null references venues(id),
  day date not null,
  views int not null default 0,
  favorites int not null default 0,
  bookings int not null default 0,
  orders int not null default 0,
  revenue numeric(12,2) not null default 0,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists notifications (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null references users(id),
  channel int not null,
  title varchar(160) not null,
  body text not null,
  is_read boolean not null default false,
  sent_at_utc timestamptz,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists push_tokens (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null references users(id),
  device_id varchar(128) not null,
  token text not null,
  platform varchar(32) not null,
  is_active boolean not null default true,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists translations (
  id uuid primary key default gen_random_uuid(),
  entity_name varchar(128) not null,
  entity_id uuid not null,
  field_name varchar(64) not null,
  language_code varchar(8) not null,
  value text not null,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists audit_log (
  id uuid primary key default gen_random_uuid(),
  user_id uuid references users(id),
  entity_name varchar(128) not null,
  entity_id uuid not null,
  action varchar(64) not null,
  changes_json jsonb not null default '{}'::jsonb,
  ip_address varchar(64) not null default '',
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

create table if not exists moderation_queue (
  id uuid primary key default gen_random_uuid(),
  entity_name varchar(128) not null,
  entity_id uuid not null,
  payload_json jsonb not null default '{}'::jsonb,
  status int not null default 0,
  assigned_moderator_user_id uuid references users(id),
  resolution_notes text,
  created_at_utc timestamptz not null default now(),
  is_deleted boolean not null default false
);

