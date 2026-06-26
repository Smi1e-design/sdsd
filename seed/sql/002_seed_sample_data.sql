insert into roles (code, name, description)
values
  ('User', 'User', 'Registered end user'),
  ('Expert', 'Expert', 'Curated reviewer'),
  ('VenueManager', 'Venue Manager', 'Assigned venue operator'),
  ('Moderator', 'Moderator', 'Content moderator'),
  ('Admin', 'Admin', 'Platform administrator'),
  ('SuperAdmin', 'Super Admin', 'Full system access')
on conflict (code) do nothing;

insert into cities (code, name_ru, name_tg, name_en)
values
  ('dushanbe', 'Душанбе', 'Душанбе', 'Dushanbe'),
  ('khujand', 'Худжанд', 'Хуҷанд', 'Khujand'),
  ('bokhtar', 'Бохтар', 'Бохтар', 'Bokhtar')
on conflict (code) do nothing;

insert into districts (city_id, code, name_ru, name_tg, name_en)
select id, code || '-central', name_ru || ' Центр', name_tg || ' Марказ', name_en || ' Central'
from cities
on conflict (code) do nothing;

insert into venue_categories (code, name_ru, name_tg, name_en)
values
  ('restaurant', 'Ресторан', 'Ресторан', 'Restaurant'),
  ('choykhona', 'Чайхана', 'Чойхона', 'Choykhona'),
  ('toykhona', 'Тойхона', 'Тӯйхона', 'Toykhona'),
  ('recreation-zone', 'Зона отдыха', 'Минтақаи истироҳат', 'Recreation Zone')
on conflict (code) do nothing;

insert into cuisines (code, name_ru, name_tg, name_en)
values
  ('tajik', 'Таджикская', 'Таомҳои тоҷикӣ', 'Tajik'),
  ('uzbek', 'Узбекская', 'Таомҳои ӯзбекӣ', 'Uzbek'),
  ('european', 'Европейская', 'Таомҳои аврупоӣ', 'European')
on conflict (code) do nothing;

insert into features (code, name_ru, name_tg, name_en, feature_group)
values
  ('halal', 'Халяль', 'Ҳалол', 'Halal', 'labels'),
  ('namozxona', 'Намозхона', 'Намозхона', 'Prayer Room', 'amenities'),
  ('ramadan', 'Рамадан режим', 'Ҳолати Рамазон', 'Ramadan Mode', 'special'),
  ('family', 'Семейный', 'Оилавӣ', 'Family Friendly', 'audience')
on conflict (code) do nothing;

insert into venues (
  category_id, city_id, district_id, slug, name, short_description, description, kind,
  address_city, address_district, address_street, address_building,
  latitude, longitude, phone_number, price_level_min, price_level_max,
  halal_certified, serves_alcohol, has_prayer_room, supports_ramadan_mode, average_rating, honesty_score
)
select
  vc.id,
  c.id,
  d.id,
  'rohat-garden',
  'Rohat Garden',
  'Toykhona for weddings and family banquets',
  'Large-capacity toykhona with halal menus, parking, and family event packages.',
  2,
  c.name_en,
  d.name_en,
  'Rudaki Avenue',
  '18A',
  38.5733,
  68.7864,
  '+992900000001',
  80,
  250,
  true,
  false,
  true,
  true,
  4.8,
  4.6
from venue_categories vc
cross join cities c
join districts d on d.city_id = c.id
where vc.code = 'toykhona' and c.code = 'dushanbe'
limit 1
on conflict (slug) do nothing;

