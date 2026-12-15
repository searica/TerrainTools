<table>
	<tbody>
		<tr>
			<th align="center">Version</th>
			<th align="center">Notes</th>
		</tr>
		<tr>
			<td align="center">1.6.2</td>
			<td align="left">
				<ul>
					<li>Updated to handle new snow mechanics in Deep North.</li>
					<li>Added config setting to adjust the effective tool radius when performing a placement check for a terrain operation.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.6.1</td>
			<td align="left">
				<ul>
					<li>Adds optional integration with AdvancedHeightMap to allow adjustments to the maximum allowed changes to terrain height to apply to all tools from this mod, including the precision tools.</li>
					<li>Improved the way that placement is checked for terrain tools with an increased radius.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.6.0</td>
			<td align="left">
				<ul>
					<li>Allow the reset terrain tool to be placed in deep snow to avoid frustration when resetting terrain in the Deep North.</li>
					<li>Fixed reset terrain tool having a smaller area of effect than intended since update 1.5.5.</li>
					<li>Fixed custom piece descriptions for vanilla terrain operations.</li>
					<li>Added check to see if placing a terrain op is valid throughout the entire modified radius. This prevents using a scaled up radius to clear snow in the deep north and prevents altering terrain in no build zones. (Compatible with BuildRestrictionTweaksSync, so you can still override placement restrictions with that mod.)</li>
					<li>Fixed bug with terrain operations that had an increased radius not always properly affecting adjacent terrain chunks.</li>
					<li>Added localization support. Currently all supported languages default to the English localization but users can edit the json files in the config folder and their changes will persist even when the mod updates.</li>
					<li>Switched default keybind for adjusting sharpness back to left alt to avoid conflict with default keybinds in fly mode.</li>
					<li>Added spoiler text information to the readme on how to unlock the shovel.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.5.7</td>
			<td align="left">
				<ul>
					<li>Uploaded v1.6.0 with the wrong version string in the thunderstore manifest.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.5.6</td>
			<td align="left">
				<ul>
					<li>Fixed bug with terrain changes caused by precision tools not being saved.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.5.5</td>
			<td align="left">
				<ul>
					<li>Fixed issue lava being created in the ashlands when using precise terrain tools.</li>
					<li>Reduced vanilla issue the paint changes caused by precise terrain tools having the incorrect offset and appearing to bleed outside of the square bounds. There is still minor bleeding for cobblestone but it is much reduced.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.5.4</td>
			<td align="left">
				<ul>
					<li>Fixed issue with precision raise tool not applying the correct height change.</li>
					<li>Fixed issue with all precision tools not being applied correctly in some cases.</li>
					<li>Patched ObjectDB updates to ensure that any custom terrain operations are restored in the hash table after ObjectDB updates.</li>
					<li>Hopefully fixed intermitment issue with the terrain modifiers added by this mod sometimes not working in the middle of longer play sessions.</li>
					<li>Changed default keybind for adjusting tool radius.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.5.3</td>
			<td align="left">
				<ul>
					<li>Fixed intermitment bug with precision tools not working multiplayer.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.5.2</td>
			<td align="left">
				<ul>
					<li>Added usage tags to new terrain tools to improve sorting and filtering in build menus.</li>
					<li>Updated readme with notice about forks of the mod claiming incompability with EpicLoot.</li>
					<li>Updated Jotunn and performed multiplayer testing.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.5.1</td>
			<td align="left">
				<ul>
					<li>Bugfix: restored intended functionality for radius and sharpness modifications.</li>
					<li>Adjusted the placement of terrain tools in the hoe build menu.</li>
					<li>Improved display of terrain tool sharpness to reflect whether a tool raises or lowers (dig) terrain.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.5.0</td>
			<td align="left">
				<ul>
					<li>Updated for Deep North release!</li>
					<li>Note: I haven't fixed the non-intuitive results for precise terrrain paint tools. However the source of that issue is a vanilla bug so the mod still works just like before.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.4.1</td>
			<td align="left">
				<ul>
					<li>Updated to Jotunn 2.22.0 and restored pre Bog Witch config syncing behaviour so configs are only synced if the mod is installed on the server.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.4.0</td>
			<td align="left">
				<ul>
					<li>Quick update to get things working with the Bog Witch update. Game breaking bugs are fixed but still need to do more testing to check for any new edge cases.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.3.3</td>
			<td align="left">
				<ul>
					<li>Minor bugfix for changing config while in-game. Warning should no longer be triggered and piece ordering should remain correct.</li>
					<li>Updated Jotunn.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.3.2</td>
			<td align="left">
				<ul>
					<li>Bugfix for another issue with lava in Ashlands when using precision terrain tools.</li>
					<li>I swear stuff related to lava is fixed now and if it isn't I'll have to figure out why.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.3.1</td>
			<td align="left">
				<ul>
					<li>Bugfix for issues with lava in Ashlands when using precision raise ground.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.3.0</td>
			<td align="left">
				<ul>
					<li>Updated for Ashlands release.</li>
					<li>Note: Ashlands has some bugs with terrain paint (grass, dirt, etc) which cause visual errors.</li>
					<li>Note: This version loads without errors but may have some issues given the bugs in Vanilla terrain right now, except fixes once Vanilla is patched.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.2.6</td>
			<td align="left">
				<ul>
					<li>Fixed bug where disabling specific terrain modifiers would not update correctly.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.2.5</td>
			<td align="left">
				<ul>
					<li>Changed how embedded textures are loaded to prevent errors on Linux systems that do not have optional dependencies for the .Net framework.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.2.4</td>
			<td align="left">
				<ul>
					<li>Fixed bug that could cause NRE when swapping between Hoe and Hammer pieces.</li>
					<li>Updated Jotunn.</li>
					<li>Minor performance improvement.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.2.3</td>
			<td align="left">
				<ul>
					<li>Square terrain tools now automatically snap to the world grid.</li>
					<li>Bugfix for visual artifact that caused placement ghosts to persist after placement when placed on zone borders.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.2.2</td>
			<td align="left">
				<ul>
					<li>Change hotkeys to not be synced with server.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.2.1</td>
			<td align="left">
				<ul>
					<li>Minor performance optimizations.</li>
					<li>Fixed bug where radius couldn't be changed under specific conditions in multiplayer.</li>
					<li>Fixed bug where hardness scroll rate was being ignored.</li>
					<li>Hopefully fixed bug where the reset terrain tool would sometimes not work in multiplayer if not all players had the mod.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.2.0</td>
			<td align="left">
				<b>Update Info</b>
				<ul>
					<li>Changed configuration file format to handle the new tool. <b>You need to regenerate your config file.</b></li>
					<li>Updated README with visual examples to better explain "Sharpness".</li>
				</ul>
				<b>Features</b>
				<ul>
					<li>Added a new tool that lets you lower the ground. You'll need to delve into some crypts and find some metal to make it though.</li>
					<li>Changed hardness to display as a percentage and state whether the hardness is being changed for smoothing or for raising ground.</li>
					<li>Updated all tool descriptions to explain how to smooth terrain instead of leveling it (this is actually a Vanilla feature but the game never tells you it exists).</li>
				</ul>
				<b>Bug Fixes</b>
				<ul>
					<li>Fixed bug where the radius of the pathen tool would not visually update even though it was changed.</li>
					<li>Fixed bug where radius of raise ground would visually reset after placing it.</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.1.0</td>
			<td align="left">
				<ul>
					<li>Added feature that to allow changing tool hardness. See README for details.</li>
					<li>Icons used in the mod are now embedded in the dll</li>
					<li>Changed hover info on square terrain tools to use the same x,y,z convention as unity where y = height.</li>
					<li>Precision raise ground tool now displays both the change in height and the world coordinates.</li>
					<li>Sharpened image in mod icon.</li>
					<li>Updated README</li>
				</ul>
			</td>
		</tr>
		<tr>
			<td align="center">1.0.0-1.0.2</td>
			<td align="left">
				<ul>
					<li>Initial release.</li>
					<li>Fix image links to github in README.</li>
					<li>Fix manifest description.</li>
					<li>Really wish Thunderstore let me edit typos without uploading a new version.</li>
				</ul>
			</td>
		</tr>
	</tbody>
</table>
