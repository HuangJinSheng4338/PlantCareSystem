-- ==============================
-- 盆栽养护系统 plant_care_db 建表脚本
-- 数据库：plant_care_db
-- 字符集：utf8mb4
-- ==============================
CREATE DATABASE IF NOT EXISTS plant_care_db DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE plant_care_db;

-- 先删表（外键依赖顺序：从子表到父表）
DROP TABLE IF EXISTS remind_settings;
DROP TABLE IF EXISTS maintain_records;
DROP TABLE IF EXISTS plants;
DROP TABLE IF EXISTS user_info;

-- 1. 用户表（父表，最先创建）
CREATE TABLE user_info (
    user_id INT PRIMARY KEY AUTO_INCREMENT COMMENT '用户主键ID',
    username VARCHAR(30) NOT NULL UNIQUE COMMENT '登录账号，唯一',
    password VARCHAR(50) NOT NULL COMMENT '密码',
    create_time DATETIME DEFAULT CURRENT_TIMESTAMP COMMENT '注册时间'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='系统用户表';

-- 2. 盆栽信息表（依赖 user_info）
CREATE TABLE plants (
    plant_id INT PRIMARY KEY AUTO_INCREMENT COMMENT '盆栽主键ID',
    user_id INT NOT NULL COMMENT '所属用户ID',
    name VARCHAR(50) NOT NULL COMMENT '盆栽名称',
    variety VARCHAR(50) COMMENT '品种',
    location VARCHAR(50) COMMENT '摆放位置',
    buy_date DATE COMMENT '购入日期',
    remark VARCHAR(200) COMMENT '养护备注，如喜光、怕涝',
    image_url VARCHAR(500) COMMENT '图片地址(OSS URL)',
    create_time DATETIME DEFAULT CURRENT_TIMESTAMP COMMENT '记录创建时间',
    FOREIGN KEY (user_id) REFERENCES user_info(user_id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='盆栽基础信息表';

-- 3. 养护记录表（依赖 plants）
CREATE TABLE maintain_records (
    record_id INT PRIMARY KEY AUTO_INCREMENT COMMENT '养护记录主键ID',
    plant_id INT NOT NULL COMMENT '关联盆栽ID',
    maintain_type VARCHAR(20) NOT NULL COMMENT '养护类型：浇水/施肥/修剪/换盆',
    operate_time DATETIME NOT NULL COMMENT '养护操作时间',
    remark VARCHAR(200) COMMENT '本次操作备注',
    FOREIGN KEY (plant_id) REFERENCES plants(plant_id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='养护操作记录表';

-- 4. 定时提醒配置表（指定时间版本，依赖 plants）
CREATE TABLE remind_settings (
    remind_id INT PRIMARY KEY AUTO_INCREMENT COMMENT '提醒配置主键ID',
    plant_id INT NOT NULL COMMENT '关联盆栽ID',
    remind_type VARCHAR(20) NOT NULL COMMENT '提醒类型：浇水提醒/施肥提醒',
    target_remind_time DATETIME NOT NULL COMMENT '指定提醒时间',
    is_enable TINYINT(1) DEFAULT 1 COMMENT '是否启用提醒：1启用，0关闭',
    is_triggered TINYINT(1) DEFAULT 0 COMMENT '是否已经触发过提醒：0未提醒，1已提醒',
    FOREIGN KEY (plant_id) REFERENCES plants(plant_id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='盆栽定时提醒配置表（指定具体时间）';

-- ==============================
-- 初始化测试数据
-- ==============================
-- 插入用户（密码：123456，md5：e10adc3949ba59abbe56e057f20f883e）
INSERT INTO user_info (username, password) VALUES
('admin', 'e10adc3949ba59abbe56e057f20f883e');

-- 插入盆栽
INSERT INTO plants (user_id, name, variety, location, buy_date, remark, image_url) VALUES
(1, '绿萝', '天南星科', '阳台', '2026-10-01', '喜阴，多浇水', 'https://java-web-project-13859154338.oss-cn-beijing.aliyuncs.com/PlantCareSystem/20261124112555_d7977a.png'),
(1, '蝴蝶兰', '粉花蝴蝶兰', '窗台', '2026-10-15', '喜阳光，少浇水', 'https://java-web-project-13859154338.oss-cn-beijing.aliyuncs.com/PlantCareSystem/20261125204741_905b2e.png'),
(1, '仙人掌', '仙人掌科', '书桌', '2026-11-01', '极度耐旱', 'https://java-web-project-13859154338.oss-cn-beijing.aliyuncs.com/PlantCareSystem/20261125204404_24a640.png');

-- 插入养护记录
INSERT INTO maintain_records (plant_id, maintain_type, operate_time, remark) VALUES
(1, '浇水', '2023-11-20 10:00:00', '浇透了'),
(1, '修剪', '2023-11-21 14:30:00', '剪掉了一片黄叶'),
(3, '浇水', '2023-11-18 09:00:00', '稍微喷了点水');

-- 插入提醒配置
INSERT INTO remind_settings (plant_id, remind_type, target_remind_time, is_enable, is_triggered) VALUES
(1, '浇水提醒', '2026-11-20 10:00:00', 1, 0),
(3, '浇水提醒', '2026-11-25 09:00:00', 1, 0);
