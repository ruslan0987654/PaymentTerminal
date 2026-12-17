-- Safe-ish seed script: ON CONFLICT prevents duplicate reference rows.
INSERT INTO categories(category_code,category_name,accent_color,icon_name) VALUES
('BANK','Bank xidmətləri','#4291FF','credit-card'),
('MOBILE','Mobil operatorlar','#E15E69','smartphone'),
('UTILITY','Kommunal xidmətlər','#F09F4B','zap'),
('INTERNET','İnternet və TV','#A67BE8','wifi'),
('GOVERNMENT','Dövlət ödənişləri','#35BEAE','landmark'),
('OTHER','Digər xidmətlər','#3DBE82','grid')
ON CONFLICT(category_code) DO NOTHING;

INSERT INTO services(category_id,service_name,service_type)
SELECT category_id,'Bank kartının artırılması','CARD_TOPUP' FROM categories WHERE category_code='BANK'
ON CONFLICT(service_type) DO NOTHING;
INSERT INTO services(category_id,service_name,service_type)
SELECT category_id,'Kartdan-karta köçürmə','CARD_TRANSFER' FROM categories WHERE category_code='BANK'
ON CONFLICT(service_type) DO NOTHING;
INSERT INTO services(category_id,service_name,service_type)
SELECT category_id,'Azercell','MOBILE_AZERCELL' FROM categories WHERE category_code='MOBILE'
ON CONFLICT(service_type) DO NOTHING;
INSERT INTO services(category_id,service_name,service_type)
SELECT category_id,'Bakcell','MOBILE_BAKCELL' FROM categories WHERE category_code='MOBILE'
ON CONFLICT(service_type) DO NOTHING;
INSERT INTO services(category_id,service_name,service_type)
SELECT category_id,'Nar','MOBILE_NAR' FROM categories WHERE category_code='MOBILE'
ON CONFLICT(service_type) DO NOTHING;
INSERT INTO services(category_id,service_name,service_type)
SELECT category_id,'Elektrik','UTILITY_ELECTRIC' FROM categories WHERE category_code='UTILITY'
ON CONFLICT(service_type) DO NOTHING;
INSERT INTO services(category_id,service_name,service_type)
SELECT category_id,'Qaz','UTILITY_GAS' FROM categories WHERE category_code='UTILITY'
ON CONFLICT(service_type) DO NOTHING;
INSERT INTO services(category_id,service_name,service_type)
SELECT category_id,'Su','UTILITY_WATER' FROM categories WHERE category_code='UTILITY'
ON CONFLICT(service_type) DO NOTHING;
INSERT INTO services(category_id,service_name,service_type)
SELECT category_id,'CityNet internet','INTERNET_CITYNET' FROM categories WHERE category_code='INTERNET'
ON CONFLICT(service_type) DO NOTHING;
INSERT INTO services(category_id,service_name,service_type)
SELECT category_id,'Ailə TV','TV_AILE' FROM categories WHERE category_code='INTERNET'
ON CONFLICT(service_type) DO NOTHING;
INSERT INTO services(category_id,service_name,service_type)
SELECT category_id,'Təhsil ödənişi','GOV_EDUCATION' FROM categories WHERE category_code='GOVERNMENT'
ON CONFLICT(service_type) DO NOTHING;
INSERT INTO services(category_id,service_name,service_type)
SELECT category_id,'Cərimə ödənişi','GOV_FINE' FROM categories WHERE category_code='GOVERNMENT'
ON CONFLICT(service_type) DO NOTHING;
INSERT INTO services(category_id,service_name,service_type)
SELECT category_id,'Digər xidmət haqqı','OTHER_FEE' FROM categories WHERE category_code='OTHER'
ON CONFLICT(service_type) DO NOTHING;

INSERT INTO users(first_name,last_name,phone,email,password_hash) VALUES ('Test','Bir','0500000001','test1@example.test','UGF5UG9pbnREZW1vU2FsdA==.JrA/5EgnH0pbLwBB7weSjXj41VStrfctyKx9v12AFgs='),('Test','Iki','0500000002','test2@example.test','UGF5UG9pbnREZW1vU2FsdA==.JrA/5EgnH0pbLwBB7weSjXj41VStrfctyKx9v12AFgs=') ON CONFLICT DO NOTHING;
INSERT INTO bank_cards(user_id,card_number,balance) SELECT user_id,'4111111111111111',250 FROM users WHERE email='test1@example.test' ON CONFLICT DO NOTHING;
INSERT INTO bank_cards(user_id,card_number,balance) SELECT user_id,'5555555555554444',500 FROM users WHERE email='test2@example.test' ON CONFLICT DO NOTHING;
INSERT INTO operators(operator_name) VALUES ('Azercell'),('Bakcell'),('Nar')
ON CONFLICT(operator_name) DO NOTHING;
INSERT INTO operator_prefixes(operator_id,prefix)
SELECT operator_id,prefix FROM operators CROSS JOIN (VALUES ('050'),('051')) AS p(prefix)
WHERE operator_name='Azercell' ON CONFLICT DO NOTHING;
INSERT INTO operator_prefixes(operator_id,prefix)
SELECT operator_id,prefix FROM operators CROSS JOIN (VALUES ('055'),('099')) AS p(prefix)
WHERE operator_name='Bakcell' ON CONFLICT DO NOTHING;
INSERT INTO operator_prefixes(operator_id,prefix)
SELECT operator_id,prefix FROM operators CROSS JOIN (VALUES ('070'),('077')) AS p(prefix)
WHERE operator_name='Nar' ON CONFLICT DO NOTHING;

INSERT INTO providers(provider_name,provider_type) VALUES ('CityNet','INTERNET'),('Ailə TV','TV')
ON CONFLICT(provider_name) DO NOTHING;

-- Example subscriber/account numbers used in the service payment screens.
INSERT INTO service_accounts(service_id,account_number,account_holder,debt)
SELECT service_id, seed.account, seed.holder, seed.debt
FROM (VALUES
('MOBILE_AZERCELL','0501234567','Test mobil abunəçi',0.00),
('MOBILE_BAKCELL','0551234567','Test mobil abunəçi',0.00),
('MOBILE_NAR','0701234567','Test mobil abunəçi',0.00),
('UTILITY_ELECTRIC','EL-100200','Test elektrik abunəçisi',42.50),
('UTILITY_GAS','GA-200300','Test qaz abunəçisi',18.75),
('UTILITY_WATER','WA-300400','Test su abunəçisi',12.00),
('INTERNET_CITYNET','CN-400500','Test internet abunəçisi',25.00),
('TV_AILE','TV-500600','Test TV abunəçisi',15.00),
('GOV_EDUCATION','EDU-600700','Test tələbə hesabı',120.00),
('GOV_FINE','FINE-700800','Test cərimə hesabı',75.00),
('OTHER_FEE','OTH-800900','Test xidmət hesabı',10.00)
) AS seed(service_type,account,holder,debt)
JOIN services s ON s.service_type=seed.service_type
ON CONFLICT(service_id,account_number) DO NOTHING;

INSERT INTO service_fees(service_id,rate,fixed_amount)
SELECT service_id,0.01,0.10 FROM services
ON CONFLICT(service_id) DO NOTHING;

INSERT INTO terminal_balance(balance)
SELECT 5000.00 WHERE NOT EXISTS (SELECT 1 FROM terminal_balance);

INSERT INTO terminal_cash(denomination,quantity) VALUES
(1,100),(5,100),(10,100),(20,50),(50,20),(100,10)
ON CONFLICT DO NOTHING;

