# FixAvatarAnimatorScaling 
   
This mod makes a couple tweaks to scaling detection and universal scaling and allows an extended gesture scaling range. 

**Extend gesture scaling range to user defined limits (up to world limits**)
Gesture scaling was limited to the 'safe range' of 0.2-5m but why not let the user get bigger or smaller if they want? Sure some menus can break, but that is why this is a mod letting you do this. 

**Suppress BlockScalingDetection() on avatar load to allow animator to set scale.** 
This is useful for existing avatars that used animator scaling and restores the ability to have profiles save avatar scale via animator parameters without the user having to interact with the scaling slider in advanced avatars. [Issue regarding this was posted here](https://github.com/ChilloutVR-Team/ChilloutVR-Issues/issues/2179)

**Bypass 0.2-5m limits and use 0.01-10000m or world limits if exist**
Lets user initiated universal scaling use the full range available. This will not change much in the base game, as the sliders limit the range. However it does fix this edge case [Universal scaling - Can not reset avatar height if uploaded height is lower then 0.20 meters](https://github.com/ChilloutVR-Team/ChilloutVR-Issues/issues/2183)