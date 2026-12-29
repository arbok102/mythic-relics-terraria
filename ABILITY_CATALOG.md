# Efeitos de runtime

Versão 0.4.0. Cada efeito pode ser desativado individualmente. O servidor pode bloquear IDs em RelicConfig.DisabledEffects. Os limites gerais estão em KNOWN_ISSUES.md.

| ID | Origem | Evento | Comportamento atual |
|---|---|---|---|
| `GiantLife` | GiantHeart | Equip | +40 de vida máxima. |
| `GiantDefense` | GiantHeart | Equip | +6 de defesa. |
| `GiantKnockback` | GiantHeart | Equip | Imunidade a repulsão. |
| `GiantBarrier` | GiantHeart | Hurt | Ao cruzar 20% de vida, absorve dano equivalente a 20% da vida máxima. Dura até 10 s; recarga de 90 s. Não funciona em PvP. |
| `HermesMovement` | HermesBoots | Equip | +10% de velocidade de movimento. |
| `HermesRunning` | HermesBoots | Run | Velocidade básica de corrida de 6 blocos de velocidade interna; preserva botas mais rápidas. |
| `HermesAcceleration` | HermesBoots | Run | +20% de aceleração de corrida. |
| `HermesTerrain` | HermesBoots | Run | Permite saltos contínuos com o controle normal de pulo. |
| `NjordBreathing` | NjordRing | Equip | Permite respirar debaixo d'água. |
| `NjordSwimming` | NjordRing | Equip | Permite nadar usando os controles normais. |
| `NjordLiquidMovement` | NjordRing | Biome | Remove a lentidão da água e aumenta a velocidade horizontal em água em 30%. |
| `NjordRegeneration` | NjordRing | Biome | +1 de vida por segundo enquanto submerso em água, sujeito à regeneração normal do Terraria. |
| `MerlinMana` | MerlinRobe | Equip | +60 de mana máxima. |
| `MerlinDamage` | MerlinRobe | Equip | +12% de dano mágico. |
| `MerlinEconomy` | MerlinRobe | Equip | Reduz o custo de mana em 15%. |
| `HerculesDefense` | HerculesCuirass | Equip | +15 de defesa. |
| `HerculesKnockback` | HerculesCuirass | Equip | Imunidade a repulsão. |
| `HerculesContactResistance` | HerculesCuirass | Hurt | Reduz em 10% o dano de contato de NPCs. |
| `PhoenixRebirth` | PhoenixFeather | FatalDamage | Evita dano fatal fora do PvP e restaura 30% da vida máxima. 3 s de imunidade; recarga de 180 s, preservada ao sair. |
| `BaldurDefense` | BaldurShield | Equip | +12 de defesa. |
| `BaldurResistance` | BaldurShield | Hurt | Reduz o dano final recebido em 15%. |
| `SleipnirFootsteps_ExtraJumps` | SleipnirFootsteps | Movement | Concede 2 saltos adicionais nativos. |
| `SleipnirFootsteps_AirSpeed` | SleipnirFootsteps | Movement | +30% de velocidade horizontal no ar. |
| `SleipnirFootsteps_JumpBoost` | SleipnirFootsteps | Movement | Aumenta a velocidade inicial do salto em 1 unidades. |
| `SleipnirFootsteps_WallSlide` | SleipnirFootsteps | Equip | Permite aderir e deslizar pelas paredes. |
| `SleipnirFootsteps_FallImmunity` | SleipnirFootsteps | Equip | Imunidade a dano de queda. |
| `SleipnirFootsteps_LandingShot` | SleipnirFootsteps | Movement | Aterrissar após queda rápida gera projétil automático de 28 de dano base; recarga de 1.5 s. |
| `SusanooSandals_MoveSpeed` | SusanooSandals | Equip | +15% de velocidade de movimento. |
| `SusanooSandals_RunShot` | SusanooSandals | Movement | Correr gera projétil automático de 24 de dano base; recarga de 1 s. |
| `SusanooSandals_Reflect` | SusanooSandals | Equip | Reflete flechas hostis vanilla comuns próximas; recarga de 2 s. Não reescreve ataques especiais de chefes. |
| `NezhaWheels_MoveSpeed` | NezhaWheels | Equip | +25% de velocidade de movimento. |
| `NezhaWheels_RunShot` | NezhaWheels | Movement | Correr gera projétil automático de 32 de dano base; recarga de 0.75 s. |
| `NezhaWheels_FlyShot` | NezhaWheels | Movement | Voar gera projétil automático de 30 de dano base; recarga de 1 s. |
| `NezhaWheels_LandingShot` | NezhaWheels | Movement | Aterrissar após queda rápida gera projétil automático de 42 de dano base; recarga de 2 s. |
| `NezhaWheels_FireImmunity` | NezhaWheels | Equip | Imunidade a Em Chamas e Queimadura. |
| `IcarusWings_Wings` | IcarusWings | Movement | Concede voo nativo por até 2.5 s; preserva asas mais duradouras. |
| `IcarusWings_AirSpeed` | IcarusWings | Movement | +15% de velocidade horizontal no ar. |
| `IcarusWings_FallImmunity` | IcarusWings | Equip | Imunidade a dano de queda. |
| `IcarusWings_FlyShot` | IcarusWings | Movement | Voar gera projétil automático de 22 de dano base; recarga de 1 s. |
| `ReinforcedIcarusWings_InfiniteWings` | ReinforcedIcarusWings | Movement | Reabastece automaticamente o tempo de voo enquanto equipado. |
| `ReinforcedIcarusWings_AirSpeed` | ReinforcedIcarusWings | Movement | +40% de velocidade horizontal no ar. |
| `ReinforcedIcarusWings_JumpBoost` | ReinforcedIcarusWings | Movement | Aumenta a velocidade inicial do salto em 2.5 unidades. |
| `ReinforcedIcarusWings_FallImmunity` | ReinforcedIcarusWings | Equip | Imunidade a dano de queda. |
| `ReinforcedIcarusWings_FlyShot` | ReinforcedIcarusWings | Movement | Voar gera projétil automático de 60 de dano base; recarga de 0.583333 s. |
| `ReinforcedIcarusWings_Reflect` | ReinforcedIcarusWings | Equip | Reflete flechas hostis vanilla comuns próximas; recarga de 2 s. Não reescreve ataques especiais de chefes. |
| `AriadneThread_SafeReturn` | AriadneThread | FatalDamage | Registra chão seguro e retorna em dano fatal, com 20% da vida; recarga de 180 s. Desativado durante chefes e PvP. |
| `WukongSash_MeleeSize` | WukongSash | Equip | +25% de tamanho para armas corpo a corpo compatíveis. |
| `WukongSash_MeleeSpeed` | WukongSash | Equip | +10% de velocidade de ataque corpo a corpo. |
| `WukongSash_MoveSpeed` | WukongSash | Equip | +10% de velocidade de movimento. |
| `WukongSash_HitShot` | WukongSash | Hit | Acertar gera projétil automático de 18 de dano base; recarga de 1.5 s. |
| `GaneshaBelt_KnockbackImmunity` | GaneshaBelt | Equip | Imunidade a repulsão. |
| `GaneshaBelt_Purify` | GaneshaBelt | Periodic | Remove periodicamente debuffs comuns elegíveis; intervalo de 5 s. Não remove doenças de poções. |
| `BrokkBracelet_MiningSpeed` | BrokkBracelet | Equip | Reduz o intervalo de mineração em 25%. |
| `BrokkBracelet_Reach` | BrokkBracelet | Equip | +3 blocos de alcance. |
| `SindriBracelet_TreasureSight` | SindriBracelet | Equip | Destaca tesouros e habilita informações de minérios. |
| `SindriBracelet_OreBonus` | SindriBracelet | Equip | 15% de chance de um minério ou gema adicional em blocos vanilla elegíveis. |
| `HephaestusGloves_ReforgeDiscount` | HephaestusGloves | Equip | Reduz custos de reforja em 20%; descontos combinados têm teto de 50%. |
| `HephaestusGloves_AmmoEconomy` | HephaestusGloves | Equip | 15% de chance de economizar munição; Ártemis afeta somente flechas. |
| `MagnesHeart_PickupRange` | MagnesHeart | Equip | Atrai itens, moedas, corações e mana em até 30 blocos. |
| `MidasCrown_CoinValue` | MidasCrown | Equip | +30% de valor monetário para inimigos abatidos pelo portador; exclui estátuas. |
| `MidasCrown_DebuffHit` | MidasCrown | Hit | Acertos normais aplicam a marca elemental desta relíquia por 3 s. |
| `DemeterRing_HerbHarvest` | DemeterRing | Equip | Colhe uma erva madura próxima a cada 2 s; replanta se houver semente no inventário. |
| `FreyaNecklace_Discount` | FreyaNecklace | Equip | Habilita o desconto nativo nas lojas. |
| `FreyaNecklace_FishingPower` | FreyaNecklace | Equip | +15 de poder de pesca. |
| `LakshmiLotus_Luck` | LakshmiLotus | Equip | +0.2 de sorte. |
| `LakshmiLotus_OreBonus` | LakshmiLotus | Equip | 10% de chance de um minério ou gema adicional em blocos vanilla elegíveis. |
| `LonoSeed_CropHealing` | LonoSeed | Equip | Colher uma erva madura recupera 5 de vida. |
| `LonoSeed_HealAura` | LonoSeed | Periodic | Cura 2 de vida do portador e aliados da mesma equipe próximos a cada 3 s. |
| `InariMantle_Collector` | InariMantle | Equip | Raposa espiritual permanente e atração de recursos em 30 blocos. |
| `InariMantle_HerbHarvest` | InariMantle | Equip | Colhe uma erva madura próxima a cada 3 s; replanta se houver semente no inventário. |
| `FlamingGoldenEyes_ReforgeDiscount` | FlamingGoldenEyes | Equip | Reduz custos de reforja em 30%; descontos combinados têm teto de 50%. |
| `SeshatSeal_PrefixPower` | SeshatSeal | Equip | +8% de dano da classe da arma empunhada quando ela tem um modificador. |
| `SeshatSeal_ReforgeDiscount` | SeshatSeal | Equip | Reduz custos de reforja em 10%; descontos combinados têm teto de 50%. |
| `HeimdallEye_CreatureSight` | HeimdallEye | Equip | Destaca criaturas e habilita o analisador de formas de vida. |
| `ApolloEye_Light` | ApolloEye | Equip | Ilumina a área ao redor do portador. |
| `ApolloEye_NightVision` | ApolloEye | Equip | Melhora a visão em ambientes escuros. |
| `ApolloEye_PeriodicShot` | ApolloEye | Periodic | Ataca inimigos próximos automaticamente com 25 de dano base a cada 1.5 s. |
| `HorusEye_TreasureSight` | HorusEye | Equip | Destaca tesouros e habilita informações de minérios. |
| `HorusEye_TrapSight` | HorusEye | Equip | Destaca armadilhas com o sistema nativo. |
| `ThothMonocle_Information` | ThothMonocle | Equip | Habilita as informações dos acessórios informativos nativos. |
| `ThothMonocle_BuffDuration` | ThothMonocle | Equip | Prolonga novos buffs positivos elegíveis em 25%, até 10 minutos. |
| `OdinVision_ExposeMark` | OdinVision | Hit | Acertos marcam inimigos para receber 10% mais dano durante 4 s. |
| `AthenaAegis_Block` | AthenaAegis | Hurt | 15% de chance de bloquear um golpe esquivável; recarga de 1.5 s. |
| `AthenaAegis_Reflect` | AthenaAegis | Equip | Reflete flechas hostis vanilla comuns próximas; recarga de 2 s. Não reescreve ataques especiais de chefes. |
| `AthenaAegis_CounterPower` | AthenaAegis | Equip | Bloquear fortalece o próximo ataque em 20% por até 3 s. |
| `SphinxNemesis_DiversityWard` | SphinxNemesis | Equip | Acertar com 3 classes diferentes concede 15% de redução de dano até morrer. |
| `SphinxNemesis_ReactiveShot` | SphinxNemesis | Hurt | Receber dano gera projétil automático de 28 de dano base; recarga de 2 s. |
| `NuwaStone_RestWard` | NuwaStone | Hurt | Reduz o dano em 15% após 5 s fora de combate. |
| `NuwaStone_RestRegeneration` | NuwaStone | Equip | +3 de vida por segundo após 5 s fora de combate. |
| `NuwaStone_FireImmunity` | NuwaStone | Equip | Imunidade a Em Chamas e Queimadura. |
| `IsisTear_HealBoost` | IsisTear | Equip | +20% de cura de itens de recuperação de vida. |
| `IsisTear_LifeRegen` | IsisTear | Equip | +1 de vida por segundo, sujeito às regras de regeneração do Terraria. |
| `IsisTear_Purify` | IsisTear | Periodic | Remove periodicamente debuffs comuns elegíveis; intervalo de 8 s. Não remove doenças de poções. |
| `GuanYuBreastplate_Block` | GuanYuBreastplate | Hurt | 12% de chance de bloquear um golpe esquivável; recarga de 1.5 s. |
| `GuanYuBreastplate_CounterPower` | GuanYuBreastplate | Equip | Bloquear fortalece o próximo ataque em 25% por até 3 s. |
| `GuanYuBreastplate_ReactiveShot` | GuanYuBreastplate | Hurt | Receber dano gera projétil automático de 38 de dano base; recarga de 1.5 s. |
| `VishnuConch_DamageResistance` | VishnuConch | Hurt | Reduz o dano final recebido em 8%. |
| `VishnuConch_HealAura` | VishnuConch | Periodic | Cura 4 de vida do portador e aliados da mesma equipe próximos a cada 2 s. |
| `IshtarAmulet_ReactiveShot` | IshtarAmulet | Hurt | Receber dano gera projétil automático de 35 de dano base; recarga de 1.5 s. |
| `IshtarAmulet_RestWard` | IshtarAmulet | Hurt | Reduz o dano em 10% após 5 s fora de combate. |
| `EreshkigalMantle_SoulGuard` | EreshkigalMantle | Hurt | Guarda até 20 almas de abates; consome uma para reduzir um golpe em 20% e recuperar vida. |
| `EreshkigalMantle_HealOnKill` | EreshkigalMantle | Kill | Abates elegíveis recuperam 3 de vida; recarga de 2 s. |
| `KhepriScarab_Companions` | KhepriScarab | Periodic | Mantém 1 companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar. |
| `KhepriScarab_Dodge` | KhepriScarab | Hurt | 10% de chance de esquivar de um golpe elegível; recarga de 4 s. |
| `AmaterasuMirror_Reflect` | AmaterasuMirror | Equip | Reflete flechas hostis vanilla comuns próximas; recarga de 1.5 s. Não reescreve ataques especiais de chefes. |
| `AmaterasuMirror_ReactiveShot` | AmaterasuMirror | Hurt | Receber dano gera projétil automático de 40 de dano base; recarga de 2 s. |
| `TezcatlipocaMirror_Dodge` | TezcatlipocaMirror | Hurt | 10% de chance de esquivar de um golpe elegível; recarga de 3 s. |
| `TezcatlipocaMirror_HitShot` | TezcatlipocaMirror | Hit | Acertar gera projétil automático de 24 de dano base; recarga de 2 s. |
| `SekhmetJewel_LifeSteal` | SekhmetJewel | Hit | Acertos normais recuperam até 2 de vida a cada 2 s, respeitando a reserva de roubo de vida nativa. |
| `SekhmetJewel_HitShot` | SekhmetJewel | Hit | Acertar gera projétil automático de 25 de dano base; recarga de 1.5 s. |
| `SekhmetJewel_HealOnKill` | SekhmetJewel | Kill | Abates elegíveis recuperam 3 de vida; recarga de 2 s. |
| `FenrirFang_MeleeDamage` | FenrirFang | Equip | +12% de dano corpo a corpo. |
| `FenrirFang_DebuffHit` | FenrirFang | Hit | Acertos normais aplicam a marca elemental desta relíquia por 3 s. |
| `FenrirFang_HitShot` | FenrirFang | Hit | Acertar gera projétil automático de 25 de dano base; recarga de 1.33333 s. |
| `CerberusWrath_Companions` | CerberusWrath | Periodic | Mantém 3 companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar. |
| `KaliHands_MeleeSpeed` | KaliHands | Equip | +15% de velocidade de ataque corpo a corpo. |
| `KaliHands_ComboPower` | KaliHands | Equip | Até 10 acertos acumulam +12% de dano corpo a corpo; receber dano quebra o combo. |
| `KaliHands_HitShot` | KaliHands | Hit | Acertar gera projétil automático de 28 de dano base; recarga de 1 s. |
| `MauiBracelet_Pull` | MauiBracelet | Hit | Acertos puxam inimigos comuns elegíveis em direção ao portador. |
| `MauiBracelet_ArmorPenetration` | MauiBracelet | Equip | +6 de penetração de armadura. |
| `MauiBracelet_HitShot` | MauiBracelet | Hit | Acertar gera projétil automático de 22 de dano base; recarga de 1.5 s. |
| `CuchulainnHelm_LowLifeFrenzy` | CuchulainnHelm | Equip | Vida perdida concede até +30% de dano corpo a corpo e metade desse bônus em velocidade de ataque. |
| `AresBanner_CrowdPower` | AresBanner | Equip | +4% de dano corpo a corpo por inimigo próximo, até 8 inimigos. |
| `AresBanner_KillPower` | AresBanner | Kill | Abates concedem +15% de dano por 5 s. |
| `ThorBelt_CritShot` | ThorBelt | CriticalHit | Um crítico gera projétil automático de 40 de dano base; recarga de 1 s. |
| `SobekBelt_PeriodicShot` | SobekBelt | Periodic | Ataca inimigos próximos automaticamente com 35 de dano base a cada 1.33333 s. |
| `SobekBelt_WaterMove` | SobekBelt | Equip | Remove a lentidão e concede +20% de velocidade horizontal na água. |
| `LughInsignia_ComboPower` | LughInsignia | Equip | Até 10 acertos acumulam +12% de dano corpo a corpo; receber dano quebra o combo. |
| `LughInsignia_Crit` | LughInsignia | Equip | +6 pontos percentuais de chance crítica. |
| `LughInsignia_ArmorPenetration` | LughInsignia | Equip | +8 de penetração de armadura. |
| `LughInsignia_HitShot` | LughInsignia | Hit | Acertar gera projétil automático de 30 de dano base; recarga de 2 s. |
| `TlaltecuhtliHeart_LandingShot` | TlaltecuhtliHeart | Movement | Aterrissar após queda rápida gera projétil automático de 60 de dano base; recarga de 2 s. |
| `TlaltecuhtliHeart_HitShot` | TlaltecuhtliHeart | Hit | Acertar gera projétil automático de 38 de dano base; recarga de 2 s. |
| `EnkiSeal_ManaRegen` | EnkiSeal | Equip | +6 de bônus de regeneração de mana. |
| `EnkiSeal_TemporalRate` | EnkiSeal | Equip | +15% de ritmo para recargas ofensivas elegíveis; teto combinado de 60%. Não acelera ressurreições. |
| `EnkiSeal_ManaRecoveryShot` | EnkiSeal | Equip | Recuperar mana gera projétil automático de 30 de dano base; recarga de 1.5 s. |
| `ZeusNecklace_HitShot` | ZeusNecklace | Hit | Acertar gera projétil automático de 35 de dano base; recarga de 1.25 s. |
| `ZeusNecklace_PeriodicShot` | ZeusNecklace | Periodic | Ataca inimigos próximos automaticamente com 30 de dano base a cada 2 s. |
| `PoseidonFragment_HitShot` | PoseidonFragment | Hit | Acertar gera projétil automático de 35 de dano base; recarga de 1.5 s. |
| `PoseidonFragment_PeriodicShot` | PoseidonFragment | Periodic | Ataca inimigos próximos automaticamente com 30 de dano base a cada 2.5 s. |
| `RaEye_Companions` | RaEye | Periodic | Mantém 1 companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar. |
| `RaEye_DebuffHit` | RaEye | Hit | Acertos normais aplicam a marca elemental desta relíquia por 3 s. |
| `DiachronicBracelet_DelayedBlast` | DiachronicBracelet | Hit | Acertos criam explosão de 45 de dano base após 0,5 s; recarga de 1.5 s. |
| `ChangeRing_NightPower` | ChangeRing | Equip | +15% de dano durante a noite. |
| `ChangeRing_PeriodicShot` | ChangeRing | Periodic | Ataca inimigos próximos automaticamente com 32 de dano base a cada 1.5 s. |
| `BrigidRing_HealBoost` | BrigidRing | Equip | +15% de cura de itens de recuperação de vida. |
| `BrigidRing_HealingPower` | BrigidRing | Equip | Receber cura concede +12% de dano mágico por 3 s. |
| `BrigidRing_PeriodicShot` | BrigidRing | Periodic | Ataca inimigos próximos automaticamente com 25 de dano base a cada 2.5 s. |
| `TlalocBracelet_PeriodicShot` | TlalocBracelet | Periodic | Ataca inimigos próximos automaticamente com 35 de dano base a cada 1.25 s. |
| `TlalocBracelet_RainPower` | TlalocBracelet | Equip | +15% de dano mágico durante a chuva. |
| `QuetzalcoatlNecklace_HitShot` | QuetzalcoatlNecklace | Hit | Acertar gera projétil automático de 35 de dano base; recarga de 1.5 s. |
| `QuetzalcoatlNecklace_PeriodicShot` | QuetzalcoatlNecklace | Periodic | Ataca inimigos próximos automaticamente com 25 de dano base a cada 2 s. |
| `RaijinCrown_ChargeAttack` | RaijinCrown | Hit | A cada 10 acertos normais, libera uma descarga de 65 de dano base; recarga mínima de 2 s. |
| `HuitzilopochtliTotem_Companions` | HuitzilopochtliTotem | Periodic | Mantém 2 companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar. |
| `HuitzilopochtliTotem_Light` | HuitzilopochtliTotem | Equip | Ilumina a área ao redor do portador. |
| `DagdaHarp_Seasons` | DagdaHarp | Periodic | Alterna a cada 15 s: regeneração, dano, penetração e defesa. |
| `DagdaHarp_PeriodicShot` | DagdaHarp | Periodic | Ataca inimigos próximos automaticamente com 28 de dano base a cada 2 s. |
| `ShivaAshes_DelayedBlast` | ShivaAshes | Hit | Acertos criam explosão de 60 de dano base após 0,5 s; recarga de 1.5 s. |
| `ShivaAshes_KillShot` | ShivaAshes | Kill | Um abate elegível gera projétil automático de 45 de dano base; recarga de 1.5 s. |
| `PeleHeart_LavaImmunity` | PeleHeart | Equip | Imunidade à lava e proteção de blocos quentes. |
| `PeleHeart_FireImmunity` | PeleHeart | Equip | Imunidade a Em Chamas e Queimadura. |
| `PeleHeart_LandingShot` | PeleHeart | Movement | Aterrissar após queda rápida gera projétil automático de 45 de dano base; recarga de 1.5 s. |
| `PeleHeart_PeriodicShot` | PeleHeart | Periodic | Ataca inimigos próximos automaticamente com 30 de dano base a cada 2 s. |
| `KanaloaConch_Companions` | KanaloaConch | Periodic | Mantém 2 companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar. |
| `KanaloaConch_Reflect` | KanaloaConch | Equip | Reflete flechas hostis vanilla comuns próximas; recarga de 3 s. Não reescreve ataques especiais de chefes. |
| `KaneSpring_HealAura` | KaneSpring | Periodic | Cura 6 de vida do portador e aliados da mesma equipe próximos a cada 3 s. |
| `KaneSpring_ManaAura` | KaneSpring | Periodic | Recupera 8 de mana do portador e aliados da mesma equipe a cada 3 s. |
| `ShamashCrown_ExposeMark` | ShamashCrown | Hit | Acertos marcam inimigos para receber 10% mais dano durante 4 s. |
| `ShamashCrown_HitShot` | ShamashCrown | Hit | Acertar gera projétil automático de 45 de dano base; recarga de 1.5 s. |
| `HadesRing_Minions` | HadesRing | Equip | +1 slot de lacaio nativo. |
| `HadesRing_SummonDamage` | HadesRing | Equip | +10% de dano de invocação. |
| `HadesRing_KillShot` | HadesRing | Kill | Um abate elegível gera projétil automático de 25 de dano base; recarga de 1.5 s. |
| `AnubisMask_Companions` | AnubisMask | Periodic | Mantém 1 companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar. |
| `AnubisMask_SoulGuard` | AnubisMask | Hurt | Guarda até 20 almas de abates; consome uma para reduzir um golpe em 20% e recuperar vida. |
| `SolomonSeal_Sentries` | SolomonSeal | Equip | +1 slot de sentinela nativa. |
| `SolomonSeal_SummonDamage` | SolomonSeal | Equip | +10% de dano de invocação. |
| `SolomonSeal_Companions` | SolomonSeal | Periodic | Mantém 1 companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar. |
| `MorriganCloak_KillShot` | MorriganCloak | Kill | Um abate elegível gera projétil automático de 35 de dano base; recarga de 1 s. |
| `MorriganCloak_KillPower` | MorriganCloak | Kill | Abates concedem +12% de dano por 5 s. |
| `Gjallarhorn_Companions` | Gjallarhorn | Periodic | Mantém 3 companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar. |
| `HecateLantern_Companions` | HecateLantern | Periodic | Mantém 3 companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar. |
| `HecateLantern_DamageResistance` | HecateLantern | Hurt | Reduz o dano final recebido em 5%. |
| `HecateLantern_HealAura` | HecateLantern | Periodic | Cura 2 de vida do portador e aliados da mesma equipe próximos a cada 3 s. |
| `OsirisAnkh_Companions` | OsirisAnkh | Periodic | Mantém 1 companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar. |
| `OsirisAnkh_DamageResistance` | OsirisAnkh | Hurt | Reduz o dano final recebido em 10%. |
| `KitsuneScroll_Companions` | KitsuneScroll | Periodic | Mantém 2 companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar. |
| `KitsuneScroll_DebuffHit` | KitsuneScroll | Hit | Acertos normais aplicam a marca elemental desta relíquia por 3 s. |
| `MonkeyKingGourd_Companions` | MonkeyKingGourd | Periodic | Mantém 3 companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar. |
| `TartarusSeed_CapturedLegion` | TartarusSeed | Periodic | Reanima até cinco criaturas derrotadas e selecionadas pela interface. Aliados usam combate espectral limitado, sem copiar IA arbitrária. |
| `GilgameshBelt_ArsenalEcho` | GilgameshBelt | Periodic | Armas armazenadas atacam por portais. Ecos compatíveis usam seus projéteis; outros usam um adaptador. Mana e munição são consumidas. Botão direito configura até 20 armas. |
| `OuroborosRing_TemporalRate` | OuroborosRing | Equip | +20% de ritmo para recargas ofensivas elegíveis; teto combinado de 60%. Não acelera ressurreições. |
| `NyxCloak_StillStealth` | NyxCloak | Equip | Invisibilidade após 5 s fora de combate, menos aggro e primeiro ataque 20% mais forte. |
| `UzumeBell_Purify` | UzumeBell | Periodic | Remove periodicamente debuffs comuns elegíveis; intervalo de 5 s. Não remove doenças de poções. |
| `UzumeBell_PeriodicShot` | UzumeBell | Periodic | Ataca inimigos próximos automaticamente com 28 de dano base a cada 2.5 s. |
| `AmaltheiaCornucopia_Provision` | AmaltheiaCornucopia | Periodic | Gera alimento e, quando necessário, coração/mana a cada 30 s; limita acúmulo no chão. |
| `LokiCrown_Morph` | LokiCrown | Equip | Botão direito seleciona uma criatura derrotada. Adapta aparência, salto, voo, defesa e imunidade à lava; mantém controles e colisão do jogador. |
| `CronosRing_SlowProjectiles` | CronosRing | Equip | Desacelera flechas hostis vanilla comuns próximas; preserva ataques especiais de chefes. |
| `CronosRing_HitShot` | CronosRing | Hit | Acertar gera projétil automático de 30 de dano base; recarga de 2 s. |
| `AtumEssence_Amplification` | AtumEssence | Equip | +10% de dano, velocidade de ataque, movimento e vida/mana básicas; sem retroalimentação recursiva. |
| `DioscuriBond_ConsentBond` | DioscuriBond | Equip | Botão direito permite oferecer, aceitar ou cancelar vínculo. Portadores vinculados próximos recuperam 3 de vida a cada 3 s. |
| `ArtemisQuiver_RangedDamage` | ArtemisQuiver | Equip | +12% de dano à distância. |
| `ArtemisQuiver_AmmoEconomy` | ArtemisQuiver | Equip | 20% de chance de economizar munição; Ártemis afeta somente flechas. |
| `ArtemisQuiver_ArrowShot` | ArtemisQuiver | Equip | Disparar flechas gera projétil automático de 25 de dano base; recarga de 1 s. |
| `ErosBow_HomingMark` | ErosBow | Hit | Acertos marcam o alvo; flechas elegíveis do portador ajustam sua trajetória em direção a ele. |
| `HouYiBow_ArrowShot` | HouYiBow | Equip | Disparar flechas gera projétil automático de 45 de dano base; recarga de 1 s. |
| `ArgosEye_Companions` | ArgosEye | Periodic | Mantém 3 companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar. |
| `MoiraiSpindle_Luck` | MoiraiSpindle | Equip | +0.1 de sorte. |
| `MoiraiSpindle_Crit` | MoiraiSpindle | Equip | +6 pontos percentuais de chance crítica. |
| `MoiraiSpindle_Dodge` | MoiraiSpindle | Hurt | 6% de chance de esquivar de um golpe elegível; recarga de 4 s. |
| `PandoraBox_PandoraPower` | PandoraBox | Equip | Variante inicial: +25% de dano e -10 de defesa enquanto equipado. |
| `PrometheusFlame_CombatFlame` | PrometheusFlame | Equip | +20% de dano durante combate e por 5 s após o último acerto. |
| `PrometheusFlame_HitShot` | PrometheusFlame | Hit | Acertar gera projétil automático de 30 de dano base; recarga de 1.5 s. |
| `PrometheusChains_BindHit` | PrometheusChains | Hit | Acertos aplicam Icor e freiam inimigos comuns elegíveis; chefes preservam sua movimentação. |
| `PrometheusChains_HitShot` | PrometheusChains | Hit | Acertar gera projétil automático de 28 de dano base; recarga de 2 s. |
| `OrpheusLyre_PeriodicShot` | OrpheusLyre | Periodic | Ataca inimigos próximos automaticamente com 35 de dano base a cada 2 s. |
| `OrpheusLyre_HealAura` | OrpheusLyre | Periodic | Cura 4 de vida do portador e aliados da mesma equipe próximos a cada 3 s. |
| `ThanatosScythe_Execute` | ThanatosScythe | Equip | Executa inimigos comuns isolados abaixo de 10% de vida; +15% de dano contra chefes abaixo de 25%. Nunca executa chefes. |
| `PersephoneVeil_SeasonSpirits` | PersephoneVeil | Periodic | Alterna a cada 10 s entre regeneração e bônus mágico. |
| `PersephoneVeil_PeriodicShot` | PersephoneVeil | Periodic | Ataca inimigos próximos automaticamente com 30 de dano base a cada 2 s. |
| `KairosHourglass_TemporalRate` | KairosHourglass | Equip | +15% de ritmo para recargas ofensivas elegíveis; teto combinado de 60%. Não acelera ressurreições. |
| `JormungandrFang_Companions` | JormungandrFang | Periodic | Mantém 1 companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar. |
| `JormungandrFang_HitShot` | JormungandrFang | Hit | Acertar gera projétil automático de 45 de dano base; recarga de 2 s. |
| `LeviathanScales_DamageResistance` | LeviathanScales | Hurt | Reduz o dano final recebido em 8%. |
| `LeviathanScales_WaterMove` | LeviathanScales | Equip | Remove a lentidão e concede +20% de velocidade horizontal na água. |
| `LeviathanScales_Companions` | LeviathanScales | Periodic | Mantém 2 companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar. |
| `HolyGrail_OverhealReserve` | HolyGrail | Equip | Guarda metade da cura excedente de poções, até metade da vida máxima; libera até 25 de vida a cada 2 s abaixo de 50% de vida. |
| `Ananta_NativeSlots` | Ananta | Equip | Até 5 slots nativos extras por progressão; exige Ananta em um slot nativo comum. Não permite Ananta dentro dos slots extras. |
| `TsukumogamiArmor_ArmorEcho` | TsukumogamiArmor | Equip | Concede 20% da defesa das peças de armadura vestidas como defesa adicional. |
| `TsukumogamiSword_WeaponEcho` | TsukumogamiSword | Equip | +10% de dano da classe da arma empunhada. |
| `TsukumogamiSword_HitShot` | TsukumogamiSword | Hit | Acertar gera projétil automático de 30 de dano base; recarga de 2 s. |
| `TritonTrident_Companions` | TritonTrident | Periodic | Mantém 2 companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar. |
| `TritonTrident_PeriodicShot` | TritonTrident | Periodic | Ataca inimigos próximos automaticamente com 35 de dano base a cada 2 s. |
| `HermesBoots_SharedStorage` | HermesBoots | Equip | Baú compartilhado de 20 espaços por mundo; botão direito para abrir. |
| `SusanooSandals_LightningStack` | SusanooSandals | Equip | Cinco acertos no mesmo alvo provocam uma descarga. |
| `NezhaWheels_FlameTrail` | NezhaWheels | Equip | Correr dispara chamas da posição dos pés a cada 0.5 s. |
| `IcarusWings_Glide` | IcarusWings | Equip | Segure salto para planar enquanto cai. |
| `ReinforcedIcarusWings_VerticalFlight` | ReinforcedIcarusWings | Equip | Acelera a subida durante voo ativo. |
| `NjordRing_UnderwaterMining` | NjordRing | Equip | Acelera a mineração debaixo d'água. |
| `GaneshaBelt_ControlImmunity` | GaneshaBelt | Equip | Imunidade a veneno, escuridão, confusão, silêncio, lentidão, fraqueza e sangramento. |
| `GaneshaBelt_PurityWard` | GaneshaBelt | Equip | Após purificar, protege contra os efeitos removidos por 2 s. |
| `BrokkBracelet_AreaMining` | BrokkBracelet | Equip | Botão direito configura área até 9×9 ou veios de até 160 blocos; respeita a picareta e blocos protegidos. |
| `HephaestusGloves_ConsumeEconomy` | HephaestusGloves | Equip | 15% de chance de preservar poções e alimentos elegíveis; não preserva colocáveis ou invocadores. |
| `HephaestusGloves_CraftEconomy` | HephaestusGloves | Equip | Chance de preservar ingredientes de poções e munições, mantendo ao menos um; essas receitas não podem ser desfeitas no Shimmer. |
| `DemeterRing_HerbYield` | DemeterRing | Equip | Colher ervas florescentes concede uma erva adicional. |
| `DemeterRing_HerbGrowth` | DemeterRing | Equip | Uma erva imatura próxima amadurece a cada 5 s. |
| `FreyaNecklace_FishingBonus` | FreyaNecklace | Equip | 20% de chance de um exemplar extra da captura; exclui missões e criaturas. |
| `LakshmiLotus_ResourceLuck` | LakshmiLotus | Equip | Adiciona 10% à chance de minérios e gemas extras. |
| `LonoSeed_CropProvision` | LonoSeed | Equip | Colheitas fornecem alimento e cura; recarga de 3 s. |
| `FlamingGoldenEyes_ControlledReforge` | FlamingGoldenEyes | Equip | Botão direito abre seleção de prefixos compatíveis, com cobrança em moedas do inventário. |
| `SeshatSeal_Inscription` | SeshatSeal | Equip | Botão direito aprimora um equipamento até +10, com custos crescentes. Armas: +2% de dano por nível; armaduras: +1 defesa; acessórios: defesa a cada dois níveis. |
| `HeimdallEye_EnemyAnalysis` | HeimdallEye | Equip | Exibe vida, defesa e distância do inimigo próximo. |
| `ThothMonocle_EnemyAnalysis` | ThothMonocle | Equip | Exibe vida, defesa e distância do inimigo próximo. |
| `OdinVision_EnemyAnalysis` | OdinVision | Equip | Exibe vida, defesa e distância do inimigo próximo. |
| `PhoenixFeather_ResurrectionBlast` | PhoenixFeather | Equip | O renascimento dispara fogo contra inimigos a até 28 blocos. |
| `SphinxNemesis_RuneBarrier` | SphinxNemesis | Equip | Três classes de dano distintas criam uma reserva de 15% da vida máxima; consome as runas e tem recarga. |
| `NuwaStone_BarrierPool` | NuwaStone | Equip | Fora de combate, cria reserva de 15% da vida máxima por até 10 s; recarga de 10 s. |
| `NuwaStone_ElementResistance` | NuwaStone | Equip | Reduz dano recebido enquanto afetado por queimadura, gelo, veneno ou eletricidade. |
| `HerculesCuirass_HitShot` | HerculesCuirass | Hit | Acertar gera projétil automático de 45 de dano base; recarga de 1.5 s. |
| `VishnuConch_AllyWard` | VishnuConch | Equip | Aliados da equipe próximos recebem 8% de resistência a dano. |
| `IshtarAmulet_BarrierPool` | IshtarAmulet | Equip | Fora de combate, cria reserva de 12% da vida máxima por até 10 s; recarga de 8 s. |
| `KhepriScarab_EmergencyWard` | KhepriScarab | Equip | Evita um golpe que deixaria a vida abaixo de 15%; recarga de 30 s; exclui PvP e golpes inevitáveis. |
| `BaldurShield_HeavyGuard` | BaldurShield | Equip | Reduz golpes que causariam ao menos 25% da vida máxima em 25%. |
| `BaldurShield_DebuffResistance` | BaldurShield | Equip | Reduz a duração inicial de debuffs comuns elegíveis em 30%. |
| `MauiBracelet_HeavyTarget` | MauiBracelet | Equip | +15% de dano contra alvos imunes a empurrões. |
| `MerlinRobe_PeriodicShot` | MerlinRobe | Periodic | Ataca inimigos próximos automaticamente com 32 de dano base a cada 1.5 s. |
| `ZeusNecklace_ChainLightning` | ZeusNecklace | Equip | Acertos disparam eletricidade contra até três inimigos próximos do alvo. |
| `RaijinCrown_ChainLightning` | RaijinCrown | Equip | Acertos disparam eletricidade contra até três inimigos próximos do alvo. |
| `DagdaHarp_SeasonAura` | DagdaHarp | Equip | A estação ativa alterna cura, fogo, enfraquecimento e gelo. |
| `ShivaAshes_ChainBlast` | ShivaAshes | Equip | Acertos disparam energia contra até três inimigos próximos. |
| `HecateLantern_CompanionSupport` | HecateLantern | Equip | Espíritos curam 3 de vida a cada 3 s. |
| `OsirisAnkh_BarrierPool` | OsirisAnkh | Equip | Fora de combate, cria reserva de 15% da vida máxima por até 10 s; recarga de 15 s. |
| `KitsuneScroll_FoxEvolution` | KitsuneScroll | Equip | A raposa cresce com a variedade de criaturas derrotadas. |
| `OuroborosRing_ResetChance` | OuroborosRing | Equip | Pode reduzir pela metade uma recarga ofensiva ativa; nunca reinicia ressurreições ou a si próprio. |
| `DioscuriBond_SharedBuffs` | DioscuriBond | Equip | Compartilha buffs vanilla temporários elegíveis com o parceiro consentido próximo. |
| `MoiraiSpindle_FortuneProc` | MoiraiSpindle | Equip | Durante combate, concede breves bênçãos aleatórias de sorte ou dano. |
| `PandoraBox_PandoraVariant` | PandoraBox | Equip | Cada caixa criada recebe uma das quatro bênçãos acompanhadas de maldição; variante preservada no item. |
| `KairosHourglass_TemporalCharge` | KairosHourglass | Equip | Combate acumula até cinco segundos de cargas; acelera recargas ofensivas elegíveis e ajuda a regenerar mana. |
| `TsukumogamiArmor_ArmorAssimilation` | TsukumogamiArmor | Equip | Botão direito consome armaduras com confirmação e registra seus dados. Ative até uma peça por posição; transfere defesa, hooks de equipamento e bônus do conjunto selecionado. |
| `TsukumogamiSword_WeaponAssimilation` | TsukumogamiSword | Equip | Botão direito consome armas com confirmação; selecione até três memórias. Acertos geram ecos de dano reduzido, com custo de mana/munição e limite de projéteis. |
| `TempestAuthority_AuthoritySynergy` | TempestAuthority | Periodic | Tempestade coordenada: três descargas encadeadas durante combate e +10% de dano elétrico da Autoridade. |
| `OceanAuthority_AuthoritySynergy` | OceanAuthority | Periodic | Domínio oceânico: redemoinhos puxam inimigos comuns, tridentes coordenados e +15% de dano enquanto submerso. |
| `SolarAuthority_AuthoritySynergy` | SolarAuthority | Periodic | Sol orbital dispara raios perfurantes, aplica julgamento e fortalece ataques solares durante o dia. |
| `LunarAuthority_AuthoritySynergy` | LunarAuthority | Periodic | Lua espectral dispara crescentes; durante a noite, +15% de dano Ranged e crescente fortalecido. |
| `DeathAuthority_AuthoritySynergy` | DeathAuthority | Periodic | Legião ampliada para oito seleções, até 40 almas e ceifadores espectrais após abates. |
| `WarAuthority_AuthoritySynergy` | WarAuthority | Hit | Seis acertos carregam um combo divino que libera três golpes espectrais; combos concedem velocidade Melee. |
| `CreationAuthority_AuthoritySynergy` | CreationAuthority | Equip | Forja superior: mineração mais rápida, +2 de alcance, desconto adicional de reforja e inscrições, economia de fabricação e mais minérios. |
| `FortuneAuthority_AuthoritySynergy` | FortuneAuthority | Equip | Prosperidade divina: +0,25 Luck, mais 15% de moedas e mais 10% de chance de recursos e capturas extras elegíveis. |
| `NatureAuthority_AuthoritySynergy` | NatureAuthority | Periodic | Santuário natural: +50 de vida, regeneração, crescimento de até três ervas e raízes que enfraquecem inimigos próximos. |
| `MagicAuthority_AuthoritySynergy` | MagicAuthority | Periodic | Três orbes especializados alternam fogo, gelo e eletricidade; +80 de mana máxima. |
| `CelestialAuthority_AuthoritySynergy` | CelestialAuthority | Movement | Mobilidade celestial: aceleração e velocidade adicionais, defesa aérea e rajadas de seis penas durante voo. |
| `IllusionAuthority_AuthoritySynergy` | IllusionAuthority | Hit | Metamorfose fortalecida, menor aggro e três ecos ilusórios de ataques elegíveis, sem recursão. |
| `EternityAuthority_AuthoritySynergy` | EternityAuthority | FatalDamage | Acelera recargas passivas elegíveis, sem acelerar ressurreições ou bloqueios. Impede uma morte recuperando 25% da vida; recarga de 300 s, compartilhando o bloqueio de salvamento do mesmo golpe. |
| `LifeAuthority_AuthoritySynergy` | LifeAuthority | Periodic | Aura vital recupera vida e purifica aliados próximos a cada 2 s, com regeneração adicional do portador. |
| `DestructionAuthority_AuthoritySynergy` | DestructionAuthority | Hit | Ataques no chão provocam cinco espinhos sísmicos e três projéteis vulcânicos; não destrói blocos do mundo. |
| `ImmortalityAuthority_AuthoritySynergy` | ImmortalityAuthority | Hurt | Camadas coordenadas: +12 defesa; bloqueia um golpe forte elegível a cada 15 s e contra-ataca com estrelas. Proteções não gastam recursos duas vezes no mesmo golpe. |
| `ArsenalAuthority_AuthoritySynergy` | ArsenalAuthority | Periodic | Arsenal de 40 armas e salvas coordenadas de três portais; preserva armas armazenadas e consome mana/munição normalmente. |
| `KnowledgeAuthority_AuthoritySynergy` | KnowledgeAuthority | Periodic | Detecção e informações universais, +10 penetração e análise periódica que expõe inimigos próximos. |
| `DivineSpark_SparkEvolution` | DivineSpark | Periodic | Evolui em oito estágios pelos chefes do mundo, sem perder estágios conquistados. Concede vida, mana, defesa e dano; do estágio 3 em diante lança pulsos de luz e do estágio 4 em diante cura aliados. No estágio 7 catalisa as fusões sem ser consumida. |
