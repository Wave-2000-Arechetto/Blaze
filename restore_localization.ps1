$root='G:\STS2mod\Blaze'
$src='G:\杀戮尖塔mod制作\顾烛煌mod\Blaze\src\main\resources\BlazeResources\localization\ZHS'
$backup=Join-Path $root ('localization_backup_'+(Get-Date -Format yyyyMMdd_HHmmss))
Copy-Item "$root\Blaze\localization" $backup -Recurse
function Snake([string]$s){([regex]::Replace($s,'([a-z0-9])([A-Z])','$1_$2')).ToUpperInvariant()}
function FormatText([string]$s){
 $s=$s.Replace(' NL ',"`n").Replace('NL',"`n")
 $s=[regex]::Replace($s,'blazemod:([^\s]+)','[gold]$1[/gold]')
 $s=[regex]::Replace($s,'[#][bryg]([^\s]+)','$1')
 $s=[regex]::Replace($s,'\*([^\s]+)','[gold]$1[/gold]')
 $s=[regex]::Replace($s,'[^\S\r\n]+','')
 foreach($term in @('灼燃损伤','灼燃伤害','秉烛','燃烛台','燃烛','燃尽','伺烛','切换姿态','燃烧','爆发','精英干员牌','元素脆弱','格挡')){
  $s=[regex]::Replace($s,'\[gold\].*?\[/gold\]|'+[regex]::Escape($term),{param($m) if($m.Value.StartsWith('[gold]')){$m.Value}else{'[gold]'+$m.Value+'[/gold]'}})
 }
 $s.Trim()
}
function WriteLoc($path,$groups){[IO.File]::WriteAllText($path,"{`n"+($groups -join ",`n`n")+"`n}`n",[Text.UTF8Encoding]::new($false))}
function Pair($k,$v){'  '+(ConvertTo-Json -InputObject $k -Compress)+': '+(ConvertTo-Json -InputObject $v -Compress)}
$cards=Get-Content "$src\cards_zh.json" -Raw|ConvertFrom-Json
$groups=@()
foreach($file in Get-ChildItem "$root\Scripts\Cards" -Recurse -Filter '*.cs'|Where-Object {$_.BaseName -ne 'BlazeCard'}){
 $name=$file.BaseName; $sourceName=switch($name){StrikeBlaze{'Strike_Blaze'} DefendBlaze{'Defend_Blaze'} HandOfHelp{'Blaze:HandofHelp'} CurseAway{'Blaze:Curse_Away'} CurseFroze{'Blaze:Curse_Froze'} CurseImpulse{'Blaze:Curse_Implusion'} CurseOriginium{'Blaze:Curse_Originium'} CurseRepression{'Blaze:Curse_Repression'} default{'Blaze:'+$name}}
 $entry=$cards.$sourceName;if(!$entry){throw "Missing source $name"}
 $code=[IO.File]::ReadAllText($file.FullName)
 $custom=@([regex]::Matches($code,'new DynamicVar\("([^"]+)"')|ForEach-Object {$_.Groups[1].Value})
 $magic=if($custom.Count){$custom[0]}else{'Amount'}
 $desc=$entry.DESCRIPTION.Replace('!D!','{Damage:diff()}').Replace('!B!','{Block:diff()}').Replace('!M!',('{'+$magic+':diff()}'))
 if($name -eq 'ToCandle'){$desc=$desc.Replace('{Amount:diff()}','1')}
 if($name -eq 'BringCandle'){$desc=$desc.Replace('{Amount:diff()}','1')}
 if($name -eq 'DeathBattle'){$desc=$desc.Replace('[E] [E]','{Amount:diff()}点能量')}
 $desc=FormatText $desc
 if($entry.UPGRADE_DESCRIPTION){$up=$entry.UPGRADE_DESCRIPTION.Replace('!D!','{Damage:diff()}').Replace('!B!','{Block:diff()}').Replace('!M!',('{'+$magic+':diff()}'));if($name -eq 'ToCandle'){$up=$up.Replace('{Amount:diff()}','1')};if($name -eq 'DeathBattle'){$up=$up.Replace('[E] [E] [E]','{Amount:diff()}点能量')};$up=FormatText $up;$desc='{IfUpgraded:show:'+$up+'|'+$desc+'}'}
 # Card-owned keywords are rendered by CanonicalKeywords, not description text.
 $desc=$desc.Replace("`n消耗。",'').Replace('保留。'+"`n",'')
 $desc=$desc.Replace('[E]','{energyPrefix:energyIcons(1)}')
 $key='BLAZE_CARD_'+(Snake $name)
 $groups+=((Pair "$key.title" $entry.NAME)+",`n"+(Pair "$key.description" $desc))
}
foreach($lang in @('zhs','eng')){WriteLoc "$root\Blaze\localization\$lang\cards.json" $groups}$powers=Get-Content "$src\powers_zh.json" -Raw|ConvertFrom-Json
$stances=Get-Content "$src\stances_zh.json" -Raw|ConvertFrom-Json
$powerGroups=@()
foreach($file in Get-ChildItem "$root\Scripts\Powers" -Filter '*.cs'|Where-Object {$_.BaseName -ne 'BlazePower'}){
 $name=$file.BaseName;$sourceName=switch($name){HandOfHelpPower{'HandofHelpPower'} ChangeTacticsPower{'ChangePower'} EmergencyCurePower{'EndTurnLoseHPPower'} default{$name}}
 $entry=$powers.('BlazeMod:'+$sourceName)
 if($name -in @('GuardStancePower','CasterStancePower')){$entry=$stances.('BlazeMod:'+$name.Replace('StancePower',''));$description=$entry.DESCRIPTION -join ''}else{if(!$entry){throw "Missing power $name"};$parts=@($entry.DESCRIPTIONS);$description=if($parts.Count -eq 1){$parts[0]}else{$parts -join '{Amount}'}}
 $description=FormatText $description
 $key='BLAZE_POWER_'+(Snake $name)
 $powerGroups+=((Pair "$key.title" $entry.NAME)+",`n"+(Pair "$key.description" $description)+",`n"+(Pair "$key.smartDescription" $description))
}
$relic=Get-Content "$src\relics_zh.json" -Raw|ConvertFrom-Json
$r=$relic.'BlazeMod:MeltPoint'
$relicGroups=@((Pair 'BLAZE_RELIC_MELT_POINT.title' $r.NAME)+",`n"+(Pair 'BLAZE_RELIC_MELT_POINT.description' (FormatText ($r.DESCRIPTIONS -join '')))+",`n"+(Pair 'BLAZE_RELIC_MELT_POINT.flavor' $r.FLAVOR))
$character=@(
 (Pair 'BLAZE_CHARACTER_BLAZE.title' '顾烛煌'),
 (Pair 'BLAZE_CHARACTER_BLAZE.titleObject' '顾烛煌'),
 (Pair 'BLAZE_CHARACTER_BLAZE.description' "罗德岛精英干员煌，`n愿为你们共同的理想燃烧生命。"),
 (Pair 'BLAZE_CHARACTER_BLAZE.cardsModifierTitle' '顾烛煌卡牌'),
 (Pair 'BLAZE_CHARACTER_BLAZE.cardsModifierDescription' '顾烛煌的卡牌现在会出现在奖励和商店中。'),
 (Pair 'BLAZE_CHARACTER_BLAZE.pronounSubject' '她'),
 (Pair 'BLAZE_CHARACTER_BLAZE.pronounObject' '她'),
 (Pair 'BLAZE_CHARACTER_BLAZE.pronounPossessive' '她的'),
 (Pair 'BLAZE_CHARACTER_BLAZE.possessiveAdjective' '她的')
) -join ",`n"
$keyword=@((Pair 'BLAZE_KEYWORD_CANDLED.title' '燃烛')+",`n"+(Pair 'BLAZE_KEYWORD_CANDLED.description' '此牌已被[gold]燃烛[/gold]。'))
foreach($lang in @('zhs','eng')){
 WriteLoc "$root\Blaze\localization\$lang\powers.json" $powerGroups
 WriteLoc "$root\Blaze\localization\$lang\relics.json" $relicGroups
 WriteLoc "$root\Blaze\localization\$lang\characters.json" @($character)
 WriteLoc "$root\Blaze\localization\$lang\card_keywords.json" $keyword
 foreach($name in @('ancients','card_library','enchantments')){WriteLoc "$root\Blaze\localization\$lang\$name.json" @()}
}
