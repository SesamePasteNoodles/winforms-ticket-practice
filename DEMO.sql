USE [石阮售票系統];
GO

-- ==============================================
-- 1. 建立 Users 資料 (2 用戶 / 2 admin / 2 黑名單)
-- ==============================================
INSERT INTO [Users] ([account], [password], [email], [full_name], [birthday], [cellphone], [is_blacklist], [is_admin]) VALUES
-- 2 個一般用戶
('user01', 'hashed_pw_user1', 'user01@example.com', '王小明', '1995-05-15', '0912345678', 0, 0),
('user02', 'hashed_pw_user2', 'user02@example.com', '陳大美', '1998-08-20', '0987654321', 0, 0),
-- 2 個管理員
('admin01', 'hashed_pw_admin1', 'admin01@example.com', '管理員一', '1990-01-01', '0900111222', 0, 1),
('admin02', 'hashed_pw_admin2', 'admin02@example.com', '管理員二', '1992-12-12', '0900333444', 0, 1),
-- 2 個黑名單用戶
('baduser01', 'hashed_pw_bad1', 'bad01@example.com', '黃牛哥', '1988-04-04', '0944555666', 1, 0),
('baduser02', 'hashed_pw_bad2', 'bad02@example.com', '棄單妹', '2000-10-10', '0955666777', 1, 0);

-- ==============================================
-- 2. 建立 Artists 資料
-- ==============================================
INSERT INTO [Artists] ([name]) VALUES
(N'Tuesday Beach Club'),
(N'pH-1'),
(N'Charlie Puth'),
(N'麋先生 MIXER'),
(N'EXO'),
(N'TIZZY BAC'),
(N'ARKis'),
(N'齊豫'),
(N'Laufey'),
(N'Accusefive告五人'),
(N'g0nny');

-- ==============================================
-- 3. 建立 Fields 資料
-- ==============================================
INSERT INTO [Fields] ([name], [city], [address], [capacity]) VALUES
(N'Hana Space 花漾展演空間', N'台北市', N'台北市中正區仁愛路一段17號10樓', 1000),
(N'Zepp New Taipei', N'新北市', N'新北市新莊區新北大道四段3號8樓', 2200),
(N'桃園陽光劇場', N'桃園市', N'桃園市大園區領航北路四段216號', 15000),
(N'高雄輕軌夢時代站旁', N'高雄市', N'高雄市前鎮區成功二路旁', 5000),
(N'台北小巨蛋', N'台北市', N'台北市松山區南京東路四段2號', 15000),
(N'SUB LIVE', N'台北市', N'尚未提供詳細地址', 500),
(N'Legacy TERA', N'台北市', N'台北市南港區市民大道八段99號', 1200),
(N'台北流行音樂中心表演廳', N'台北市', N'台北市南港區市民大道八段99號', 5000),
(N'國立體育大學綜合體育館', N'桃園市', N'桃園市龜山區文化一路250號', 15000);

-- ==============================================
-- 4. 建立 Events 資料 (3 場未來售票, 8 場售票中)
-- 備註：現在時間 2026-04-23，未來開賣為 status=1，已開賣為 status=2
-- ==============================================
INSERT INTO [Events] ([title], [artist_id], [fields_id], [sales_start_at], [sales_end_at], [status], [description], [image_cover], [image_field]) VALUES
-- 1. Tuesday Beach Club (已開賣)
(N'WWW music : Tuesday Beach Club', 1, 1, '2026-04-06 13:00:00', '2026-05-15 20:00:00', 2, 
N'韓國獨立搖滾樂團 Tuesday Beach Club, 用悠閒舒適的聲調傳遞獨有的自由與溫暖氛圍, 讓人不由自主聯想到’週二的海邊’。自 2022 年以單曲〈LOBSTER KING〉正式出道後, 透過持續的作品發行與現場演出, 描繪出從日出到日落的多樣海岸風景。他們也以「思念」與「永恆」這兩種專屬於 Tuesday Beach Club 感性的訊息為核心，在音樂世界不斷拓展加深屬於自己的篇章。', 
'https://dummyimage.com/600x400/000/fff&text=Tuesday+Beach+Club', 'https://dummyimage.com/600x400/ccc/000&text=Map'),

-- 2. pH-1 (已開賣)
(N'2026 pH-1 Live in Taipei', 2, 2, '2026-04-01 12:00:00', '2026-04-25 18:00:00', 2, 
N'睽違三年 pH-1將帶著個人專場強勢回歸 挾首爾專場完售之勢 海外首站直達台北 才剛在《Show Me The Money 12》炸完一波 和MILLI一起點燃全場的lIlBOI 要.來.了🔥 4月25日 Zepp New Taipei Let''s Party🎤✨', 
'https://dummyimage.com/600x400/000/fff&text=pH-1', 'https://dummyimage.com/600x400/ccc/000&text=Map'),

-- 3. Charlie Puth (未開賣：5/1 開賣)
(N'Charlie Puth - Whatever''s Clever! World Tour', 3, 3, '2026-05-01 12:00:00', '2026-10-18 20:00:00', 1, 
N'金曲連發！萬人合唱！葛萊美入圍肯定 突破350億次收聽天量 全球偶像新天王 CP查理 10月18日（日）桃園陽光劇場 帥氣開唱', 
'https://dummyimage.com/600x400/000/fff&text=Charlie+Puth', 'https://dummyimage.com/600x400/ccc/000&text=Map'),

-- 4. 麋先生 (已開賣)
(N'大誠保經 x 麋先生 MIXER〈大馬戲團 CircUs Max〉', 4, 4, '2026-04-10 12:00:00', '2026-05-10 19:00:00', 2, 
N'每一個你，都是大馬戲團的一員 如果可以，我們不讓任何一個你缺席 馬戲王國座位席次，最後加開 一起共度盛大的6天6夜 下週，真的要高雄見了', 
'https://dummyimage.com/600x400/000/fff&text=MIXER', 'https://dummyimage.com/600x400/ccc/000&text=Map'),

-- 5. EXO (未開賣：4/25 開賣)
(N'EXO PLANET #6 - EXhOrizon in TAIPEI', 5, 5, '2026-04-25 12:00:00', '2026-05-10 16:00:00', 1, 
N'EXO王者回歸！從北到南 全面主宰 北高雙蛋 震撼開唱', 
'https://dummyimage.com/600x400/000/fff&text=EXO', 'https://dummyimage.com/600x400/ccc/000&text=Map'),

-- 6. TIZZY BAC (已開賣)
(N'TIZZY BAC《說出我的名字》最終限定場', 6, 6, '2026-03-29 12:00:00', '2026-05-09 20:00:00', 2, 
N'當一切繁華盡落，你還記得我是誰？褪去華麗的面具、炙熱的渴求、戲劇性的堆疊。留下本能的聲音和還沒被說完的名字。願它，在你耳邊停留 如你，在黑暗之中被記得', 
'https://dummyimage.com/600x400/000/fff&text=TIZZY+BAC', 'https://dummyimage.com/600x400/ccc/000&text=Map'),

-- 7. ARKis (已開賣)
(N'ARKis末日方舟：新世紀 出道首場演唱會', 7, 7, '2026-03-21 12:00:00', '2026-05-09 17:00:00', 2, 
N'末日不是終點，是新世紀的起點。新的篇章，正式展開 ⚓️ ARKis遇上Apocalypse，這不再是關於毀滅的故事，而是一場重生的啟示。在舊世界的雜訊崩解之後，留下來的，是最純粹的聲音與信念。', 
'https://dummyimage.com/600x400/000/fff&text=ARKis', 'https://dummyimage.com/600x400/ccc/000&text=Map'),

-- 8. 齊豫 (已開賣)
(N'齊豫 風采依舊．在 台北 演唱會', 8, 8, '2026-01-23 11:00:00', '2026-05-09 19:30:00', 2, 
N'舊 是能在時間軸上被分解出來的 本色～ 所以 風骨采帛 無關乎年歲 是瞭解了七彩本是……白光 是抵達成為之後全然消失的……不懼 這是一場 為經典服務 的音樂會 風 … 采 … 依 … 舊 … 在 ～ 創作者、演奏者、歌者和來聆聽的你～不老的本心之中', 
'https://dummyimage.com/600x400/000/fff&text=CHYI+YU', 'https://dummyimage.com/600x400/ccc/000&text=Map'),

-- 9. Laufey (未開賣：4/30 開賣)
(N'Laufey: A Matter of Time Tour in Taipei', 9, 9, '2026-04-30 12:00:00', '2026-05-15 20:00:00', 1, 
N'2026葛萊美得獎得主 重返台北 ✴︎ 升級開唱 冰島爵士女伶 Laufey 穿梭古典與流行之間 讓浪漫在音符裡流動', 
'https://dummyimage.com/600x400/000/fff&text=Laufey', 'https://dummyimage.com/600x400/ccc/000&text=Map'),

-- 10. 告五人 (已開賣)
(N'Accusefive告五人 [Run, Run, Run! 黑夜狂奔]', 10, 2, '2026-03-28 12:00:00', '2026-05-17 19:30:00', 2, 
N'𝗥𝘂𝗻, 𝗥𝘂𝗻, 𝗥𝘂𝗻! 同一片黑夜底下，傻瓜，最後會狂奔到哪一個宇宙？想和你說「謝謝你，我們這一次又一起，繞世界一大圈」當所有遙不可及都瞬間靠近 當久違的距離重新熟悉 當「成長」不再是枷鎖 當你和我們選擇這些歌 成為人生的”BGM”', 
'https://dummyimage.com/600x400/000/fff&text=Accusefive', 'https://dummyimage.com/600x400/ccc/000&text=Map'),

-- 11. g0nny (已開賣)
(N'WWW music : g0nny', 11, 1, '2026-04-06 14:00:00', '2026-05-16 18:00:00', 2, 
N'以如雲般柔和的嗓音歌唱溫暖情感的韓國 R&B 創作歌手 g0nny。時而以明亮的能量傳遞甜美的愛情低語, 時而透過更加深層的音樂, 娓娓道出內心細膩而真誠的故事, 展現出寬廣的音樂光譜。', 
'https://dummyimage.com/600x400/000/fff&text=g0nny', 'https://dummyimage.com/600x400/ccc/000&text=Map');

-- ==============================================
-- 5. 建立 Sessions 資料
-- ==============================================
INSERT INTO [Sessions] ([events_id], [datetime]) VALUES
(1, '2026-05-15 20:00:00'),
(2, '2026-04-25 18:00:00'),
(3, '2026-10-18 20:00:00'),
(4, '2026-05-01 19:00:00'),
(4, '2026-05-02 19:00:00'),
(4, '2026-05-03 19:00:00'),
(5, '2026-05-09 18:00:00'),
(5, '2026-05-10 16:00:00'),
(6, '2026-05-09 20:00:00'),
(7, '2026-05-09 17:00:00'),
(8, '2026-05-09 19:30:00'),
(9, '2026-05-15 20:00:00'),
(10, '2026-05-16 19:30:00'),
(10, '2026-05-17 19:30:00'),
(11, '2026-05-16 18:00:00');

-- ==============================================
-- 6. 建立 SeatCategories (票種設定)
-- ==============================================
INSERT INTO [SeatCategories] ([name]) VALUES
(N'全區站席'),
(N'VIP 站區'),
(N'特A區搖滾站區'),
(N'一樓座席'),
(N'二樓座席'),
(N'身障席');

-- ==============================================
-- 7. 建立 Sessions_Price 資料
-- 僅抽取部分 Session 作為 Demo 價格關聯
-- ==============================================
INSERT INTO [Sessions_Price] ([sessions_id], [seatcategories_id], [price]) VALUES
(1, 1, 1480), -- Tuesday Beach Club (全區站席)
(1, 6, 740),  -- Tuesday Beach Club (身障席)
(3, 2, 10400),-- Charlie Puth (VIP 站區)
(3, 6, 2190), -- Charlie Puth (身障席)
(7, 3, 7290), -- EXO 5/9 (特A區搖滾站區)
(7, 6, 400),  -- EXO 5/9 (身障席)
(12, 1, 3980),-- Laufey (搖滾站區, 暫代全區站席分類)
(12, 6, 2490);-- Laufey (身障席)

-- ==============================================
-- 8. 建立 Seats 與 Session_Seats 資料
-- 建立少數座位驗證功能
-- ==============================================
-- 為場地 1 (Hana Space) 建立座位
INSERT INTO [Seats] ([fields_id], [categories_id], [row_number], [seat_number]) VALUES
(1, 1, 'A', 1),
(1, 1, 'A', 2),
(1, 6, 'W', 1);

-- 關聯至 Session 1 (Tuesday Beach Club)
INSERT INTO [Session_Seats] ([sessions_id], [seats_id], [status]) VALUES
(1, 1, 0), -- 0: 可售
(1, 2, 0),
(1, 3, 0);
GO

-- 1. Tuesday Beach Club (對應 9 號檔案)
UPDATE [Events] SET [image_cover] = '9_cover.png', [image_field] = '9_field.jpg' WHERE [id] = 1;

-- 2. pH-1 (對應 1 號檔案)
UPDATE [Events] SET [image_cover] = '1_cover.png', [image_field] = '1_field.png' WHERE [id] = 2;

-- 3. Charlie Puth (對應 2 號檔案)
UPDATE [Events] SET [image_cover] = '2_cover.jpg', [image_field] = '2_field.jpg' WHERE [id] = 3;

-- 4. 麋先生 (對應 3 號檔案)
UPDATE [Events] SET [image_cover] = '3_cover.jpg', [image_field] = '3_field.jpg' WHERE [id] = 4;

-- 5. EXO (對應 4 號檔案)
UPDATE [Events] SET [image_cover] = '4_cover.jpg', [image_field] = '4_field.jpg' WHERE [id] = 5;

-- 6. TIZZY BAC (對應 5 號檔案，圖片列表無 field 圖)
UPDATE [Events] SET [image_cover] = '5_cover.jpg', [image_field] = NULL WHERE [id] = 6;

-- 7. ARKis (對應 6 號檔案)
UPDATE [Events] SET [image_cover] = '6_cover.jpg', [image_field] = '6_field.jpg' WHERE [id] = 7;

-- 8. 齊豫 (對應 7 號檔案)
UPDATE [Events] SET [image_cover] = '7_cover.jpg', [image_field] = '7_field.jpg' WHERE [id] = 8;

-- 9. Laufey (對應 8 號檔案)
UPDATE [Events] SET [image_cover] = '8_cover.jpg', [image_field] = '8_field.png' WHERE [id] = 9;

-- 10. 告五人 (對應 11 號檔案，圖片列表無 field 圖)
UPDATE [Events] SET [image_cover] = '11_cover.jpg', [image_field] = NULL WHERE [id] = 10;

-- 11. g0nny (對應 10 號檔案)
UPDATE [Events] SET [image_cover] = '10_cover.jpg', [image_field] = '10_field.jpg' WHERE [id] = 11;
GO