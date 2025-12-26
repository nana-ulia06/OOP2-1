use LIBRARY_DB;
go

create table NEWS (
news_id int primary key,
news_title nvarchar(50),
news_image_path nvarchar(200))
on [primary];

insert into NEWS (news_id, news_title, news_image_path) values (1, 'NEW BOOKS', 'https://live-production.wcms.abc-cdn.net.au/c94a8733b282d0762d5579e6b2e527ce?impolicy=wcms_crop_resize&cropH=1080&cropW=1920&xPos=0&yPos=0&width=862&height=485');
insert into NEWS (news_id, news_title, news_image_path) values (2, 'Выбирай сюжет сам!', 'https://img.freepik.com/premium-photo/woman-is-reading-book-with-her-children_1293074-212125.jpg');
insert into NEWS (news_id, news_title, news_image_path) values (3, 'OLD BOOKS', 'https://static01.nyt.com/images/2016/08/18/insider/18Insider-Book/18Insider-Book-videoSixteenByNineJumbo1600.jpg');

select * from NEWS;