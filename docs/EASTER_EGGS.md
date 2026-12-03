# 季节性彩蛋装扮内部溯源记录（Easter Eggs Provenance）

> **保密约定**：本文件为仓库内部溯源记录。对外公开的 `CHANGELOG.md` 以及 GitHub / Gitee Release 更新说明中**不得明写具体节日装扮清单**，仅模糊表述为「新增若干季节性小惊喜」，保留用户在对应节日当天偶遇的惊喜感。

---

## 1. 触发机制与实现文件

- **日期解析**：`windows/app/HolidayManager.cs` -> `GetTodayHolidayOutfit(DateTime today)`
  - 农历节日通过 `.NET` 内置 `System.Globalization.ChineseLunisolarCalendar` **按当年动态换算**（自动处理闰月，绝不写死公历日期）。
  - 在 `PetWindow` 启动及跨零点日期翻转时实时刷新 `CatScene.ActiveHolidayOutfit`。
- **矢量装扮、2.5D 桌边小道具与飘落粒子**：`windows/app/HolidayArt.cs`
  - 遵循「不穿身体衣服，保留头饰 / 围巾 + 桌边 2.5D 道具 + 环境粒子」视觉设计规范。
  - 所有头饰顶高均适配 `CatScene` 画布顶部安全区，确保不裁切、不遮挡小猫视线。
- **节日当天专属祝福气泡**：`windows/app/HolidayManager.cs` -> `CheckTodayFestivalGreeting(DateTime today, string lastGreetKey)`
  - 每天仅触发一次，持久化记录于 `Preferences.LastFestivalGreetKey`（`yyyy-MM-dd:OutfitKind`）。

---

## 2. 8 款节日限定装扮清单

| 编号 | 枚举值 (`HolidayOutfitKind`) | 触发日期（动态计算） | 头饰 / 围巾 | 2.5D 桌边道具 | 环境飘落粒子 | 节日祝福气泡 |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | `SpringFestival` | **农历除夕 ～ 正月初三**（动态换算） | 喜庆醒狮红金帽 + 红金流苏围巾 | 桌边红灯笼 | 金元宝与红花瓣 | 除夕守岁 / 新春拜年双文案 |
| 2 | `MidAutumn` | **农历八月十五**（动态换算） | 玉兔耳朵发箍 | 2.5D 广式月饼盘 | 飘落金桂花 | 赏圆月团圆祝福 |
| 3 | `Halloween` | **公历 10 月 31 日** | 紫金尖顶巫师帽 | 2.5D 发光南瓜灯 | 飞舞紫黑小蝙蝠 | 不给小鱼干就捣蛋 |
| 4 | `Christmas` | **公历 12 月 24 日 ～ 12 月 25 日** | 红白绒球圣诞帽 + 金铃铛红绿围巾 | — | 晶莹雪花飘落 | 平安夜 / 圣诞双文案 |
| 5 | `NewYear` | **公历 1 月 1 日** | 彩条圆锥派对帽（绒球顶） | — | 彩色庆典彩带纸屑 | 新年闪亮祝福 |
| 6 | `DragonBoat` | **农历五月初五**（动态换算） | 箬叶小粽子发卡 | 2.5D 箬叶香粽盘 | 碧绿飘落竹叶 | 端午安康祝福 |
| 7 | `Valentines` | **农历七月初七（七夕） & 公历 2 月 14 日** | 粉红双爱心发箍 | 2.5D 玻璃瓶红玫瑰 | 粉色飘浮小爱心 | 七夕 / 情人节双文案 |
| 8 | `ChildrensDay` | **公历 6 月 1 日** | 黄色小渔夫帽 + 竹蜻蜓 | — | 七彩半透明泡泡 | 童心未泯祝福 |

---

## 3. 版本与溯源记录

- **首次引入版本**：`v1.9.6`（2026-12-03）
- **视觉定稿说明**：初版曾设计胸前小马甲，经用户预览评审后移除马甲、保留头饰/围巾、2.5D 桌边道具与全部 8 种动态粒子效果及节日祝福气泡。
