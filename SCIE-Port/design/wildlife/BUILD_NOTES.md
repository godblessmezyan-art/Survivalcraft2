官方Blender MCP/5.1.1；独立Wildlife-0.91场景。源码脚本为唯一原创几何定义；manifest绑定导出DAE哈希，overview/side/back为同一几何评审图。使用统一UV色板和原生动画骨架，原生导入与几何检查见docs/WILDLIFE-0.91.0.md；Blend设计源保存在artifacts/wildlife-blender/wildlife.blend。不是游戏截图。

## 1.22.3 动物头脸

Blender 5.1.1 后台运行 `blender -b --factory-startup --python-exit-code 1 -P scripts/New-WildlifeBlender.py`。输出路径为 artifacts/wildlife-blender。faces.png 为便于看眼眶调整了三者的展示比例，实际相对大小见 side.png。

借鉴雪怪眉骨、眼睛和面颊分层的做法。头骨中间一圈留出左右两个面，沿面向内收一圈八边形，用上缘窄暗面形成眼睑。眼底和眼睑共用顶点，取消独立眼球和白点。鸡眼朝外 62°，兔眼 55°，狐眼 41°。保留 WildlifePalette、骨架、枢轴和原生动画。猫没有改动。

## 1.22.4 自然体态

以沿脊柱和四肢的椭圆截面构造连续外形。狐狸用肩、腰、髋和跗关节区分承重轮廓，兔子用后坐的臀腿和收拢的前掌形成蹲姿，鸡以颈羽、覆羽和分层尾羽区分轮廓。眼窝上下截面按相同权重取中点，避免头颅收窄时左右眼偏移。生成命令同上。
