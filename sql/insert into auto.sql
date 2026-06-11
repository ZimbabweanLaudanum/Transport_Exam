insert into automob.dbo.drivers(driver_name) values 
(N'Губов М.А.'),
(N'Зодов У.К.'),
(N'Лапов Д.И.');

insert into automob.dbo.cars(car_name, car_driver, car_weight_limit) values 
(N'Газель', 1, 120),
(N'Volvo', 2, 240);

insert into automob.dbo.statuses (status_name) values 
(N'Создана'),
(N'В процессе'),
(N'Оплачена'),
(N'Выполнена'),
(N'Отменена')



-- SELECT c.car_id, c.car_name, d.driver_name FROM dbo.cars c join drivers d on c.car_driver=d.driver_id