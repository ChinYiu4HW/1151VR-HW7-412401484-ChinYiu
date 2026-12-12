# 1151VR-HW7-412401484-ChinYiu

Youtube 連結︰<br>
https://youtu.be/2WhN-izuZN0


說明製作流程和相關操作 ︰<br>
設定硬幣prefab (原版只有金幣更改texture增加銀幣、銅幣) +載入player 3d 模組+ 地圖3d模組<br>
建立PlayerController 功能，角色能WASD 移動<br>
增加FollowCamera 令camera 固定跟隨角色移動<br>
CoinFactory -> 隔一定時間隨參數生成隨機金、銀、銅幣 可調整（Interval / Speed / Rate）<br>
CoinController -> 控制金幣掉落 + 坐標低於某數值時會自動 Destroy<br>
GameDirector 管理計算金幣分數+ TIMER，倒計時歸0 時會跳出結算ui<br>
增加倒計時、計算分數UI <br>
增加遊戲倒數結束時會跳出結算 + 重來一局 UI<br>
增加角色待機+接金幣+ 跑步的動作<br>
