using Game;
using SCIEPort.Features.AbyssReaper;
using SCIEPort.Features.AirVehicles;
using SCIEPort.Features.DevouringEye;
using SCIEPort.Features.OmniscientEye;
using SCIEPort.Features.Poseidon;
using SCIEPort.Features.Excalibur;
using SCIEPort.Features.Codex;
using SCIEPort.Features.Blueprints;
using SCIEPort.Features.Suspension;
using SCIEPort.Features.Home;
using SCIEPort.Features.Inventory;
using Engine;
using Game.NetWork;
using SCIEPort.Features.Creatures;
using SCIEPort.Features.Chef;
using SCIEPort.Features.Santa;
using SCIEPort.Features.Tanks;
using SCIEPort.Features.Vehicles;
using SCIEPort.Features.PortableFortress;
using SCIEPort.Features.Stormhammer;
using SCIEPort.Features.Gungnir;
using SCIEPort.Features.FourSaints;
using SCIEPort.Features.Fishing;
using SCIEPort.Features.Flashlight;
using SCIEPort.Features.TidePalace;
using SCIEPort.Features.Pyramid;
using SCIEPort.Features.MountainShelter;
using SCIEPort.Features.Updates;
using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace SCIEPort.Mod
{
    /// <summary>SCNET x25.01.17 loader entry for the SCIE port.</summary>
    public sealed class SCIEPortLoader : ModLoader
    {
        private static bool s_networkPackageRegistered;

        /// <inheritdoc />
        public override void OnLoadingFinished(List<Action> actions) => actions.Add(UpdateMenuButton.AddToMainMenu);

        /// <inheritdoc />
        public override int GetMaxInstancesCount() => ComponentWildArthropodModel.MaxBones;

        /// <inheritdoc />
        public override void __ModInitialize()
        {
            if (!s_networkPackageRegistered)
            {
                PackageManager.RegisterPackage(new TwoSeatAssignmentPackage());
                PackageManager.RegisterPackage(new TankControlPackage());
                PackageManager.RegisterPackage(new VehicleActivationPackage());
                PackageManager.RegisterPackage(new StormhammerSkillPackage());
                PackageManager.RegisterPackage(new GungnirPackage());
                PackageManager.RegisterPackage(new FourSaintsPackage());
                PackageManager.RegisterPackage(new PoseidonPackage());
                PackageManager.RegisterPackage(new PoseidonV2Package());
                PackageManager.RegisterPackage(new WorldCutPackage());
                PackageManager.RegisterPackage(new VoidHorizonPackage());
                PackageManager.RegisterPackage(new VoidPortalPackage());
                PackageManager.RegisterPackage(new VoidSpacePackage());
                PackageManager.RegisterPackage(new DeathAuthorityPackage());
                PackageManager.RegisterPackage(new ExcaliburPackage());
                PackageManager.RegisterPackage(new CodexPackage());
                PackageManager.RegisterPackage(new HomeFurniturePackage());
                PackageManager.RegisterPackage(new HomeSeatingPackage());
                PackageManager.RegisterPackage(new PianoAudioPackage());
                PackageManager.RegisterPackage(new FishingCatchPackage());
                PackageManager.RegisterPackage(new TidePalacePackage());
                PackageManager.RegisterPackage(new PyramidPackage());
                PackageManager.RegisterPackage(new MountainShelterPackage());
                PackageManager.RegisterPackage(new ArthropodStingPackage());
                PackageManager.RegisterPackage(new LargeWildlifePosePackage());
                PackageManager.RegisterPackage(new RoyalArcherShotPackage());
                PackageManager.RegisterPackage(new AnubisPackage());
                PackageManager.RegisterPackage(new DuatPackage());
                PackageManager.RegisterPackage(new CastleGuardRoutePackage());
                PackageManager.RegisterPackage(new ChefPackage());
                PackageManager.RegisterPackage(new SantaVisitPackage());
                PackageManager.RegisterPackage(new RoyalGuardBowPackage());
                PackageManager.RegisterPackage(new RoyalGuardStrikePackage());
                PackageManager.RegisterPackage(new FlashlightPackage());
                s_networkPackageRegistered = true;
            }

            ModsManager.RegisterHook("BlocksInitalized", this);
            ModsManager.RegisterHook("OnMinerHit", this);
            ModsManager.RegisterHook("OnMinerDig", this);
            ModsManager.RegisterHook("AttackBody", this);
            ModsManager.RegisterHook("AttackPowerParameter", this);
            ModsManager.RegisterHook("OnCreatureInjure", this);
            ModsManager.RegisterHook("OnPlayerDead", this);
            ModsManager.RegisterHook("OnModalPanelWidgetSet", this);
            ModsManager.RegisterHook("UpdateInput", this);
            ModsManager.RegisterHook("SubsystemUpdate", this);
            ModsManager.RegisterHook("GuiUpdate", this);
            ModsManager.RegisterHook("GetMaxInstancesCount", this);
            ModsManager.RegisterHook("OnModelAnimate", this);
            ModsManager.RegisterHook("GuiDraw", this);
            ModsManager.RegisterHook("OnModelRendererDrawExtra", this);
            ModsManager.RegisterHook("ModelShaderParameter", this);
            ModsManager.RegisterHook("ChangeSkyColor", this);
            ModsManager.RegisterHook("ViewFogColor", this);
            ModsManager.RegisterHook("SaveSettings", this);
            ModsManager.RegisterHook("LoadSettings", this);
        }

        /// <inheritdoc />
        public override void OnMinerHit(
            ComponentMiner miner,
            ComponentBody componentBody,
            Vector3 hitPoint,
            Vector3 hitDirection,
            ref float attackPower,
            ref float playerProbability,
            ref float creatureProbability,
            out bool hitted)
        {
            hitted = false;
            ComponentPlayer player = miner?.ComponentPlayer;
            if (PyramidGuardianSkills.FriendlyHit(miner?.ComponentCreature, componentBody?.Entity))
            {
                attackPower = playerProbability = creatureProbability = 0f;
                hitted = true;
                return;
            }
            // Native melee can hit a rider or the body underneath the intended animal.
            if (player == null && miner?.Entity?.FindComponent<ComponentChef>(false) != null &&
                componentBody?.Entity?.FindComponent<ComponentPlayer>(false) != null)
            {
                attackPower = playerProbability = creatureProbability = 0f;
                hitted = true;
                return;
            }
            if(player!=null&&!SubsystemArtifactCodex.MayHold(player)){attackPower=0;playerProbability=0;creatureProbability=0;hitted=true;return;}
            SubsystemFourSaints fourSaints = player?.Project.FindSubsystem<SubsystemFourSaints>(false);
            if (fourSaints != null && fourSaints.IsActionLocked(player))
            {
                attackPower = 0f; playerProbability = 0f; creatureProbability = 0f; hitted = true;
                return;
            }
            int contents = Terrain.ExtractContents(miner.ActiveBlockValue);
            if(contents==ExcaliburBlock.Index&&player?.Project.FindSubsystem<SubsystemExcalibur>(false)?.Busy(player)==true)
            {attackPower=0;playerProbability=0;creatureProbability=0;hitted=true;return;}
            if (contents == StormhammerBlock.Index || contents == StormhammerAwakenedBlock.Index)
            {
                attackPower = MathUtils.Max(attackPower, contents == StormhammerAwakenedBlock.Index ? 40f : 12f);
                playerProbability = 1f; creatureProbability = 1f;
                SubsystemStormhammerBlockBehavior.OnMeleeHit(miner, componentBody, hitPoint);
            }
            float frequency = fourSaints != null ? fourSaints.AttackFrequency(player) : (contents == StormhammerAwakenedBlock.Index ? StormhammerEquipmentRules.AttackSpeedFactor : 1f);
            // Artifact default attack speed: the plain hammer and the trident each add their own 10%.
            if (contents == ArtifactCodexBlock.Index || contents == OmniscientEyeBlock.Index || contents == DevouringEyeBlock.Index || contents == BlueprintToolBlock.Index) frequency *= 1.1f;
            else if (contents == StormhammerBlock.Index) frequency *= StormhammerEquipmentRules.AttackSpeedFactor;
            else if (contents == PoseidonBlock.Index) frequency *= PoseidonRules.AttackSpeedFactor;
            else if (contents == AbyssReaperBlock.Index) frequency *= 1.1f;
            else if (contents == ExcaliburBlock.Index) frequency *= player?.Project.FindSubsystem<SubsystemExcalibur>(false)?.Frequency(player)??1.1f;
            if (frequency > 1f) miner.m_lastHitTime -= .66 * (1.0 - 1.0 / frequency);
        }

        /// <inheritdoc />
        public override void OnMinerDig(ComponentMiner miner,TerrainRaycastResult hit,ref float progress,out bool digged)
        {digged=false;if(miner?.ComponentPlayer!=null&&!SubsystemArtifactCodex.MayHold(miner.ComponentPlayer))progress=-1;}

        /// <inheritdoc />
        public override bool AttackBody(ComponentBody target, ComponentCreature attacker, Vector3 hitPoint, Vector3 hitDirection, ref float attackPower, bool isMeleeAttack)
        {
            if (PyramidGuardianSkills.FriendlyHit(attacker, target?.Entity)) { attackPower = 0f; return true; }
            var santa = attacker?.Entity.FindComponent<ComponentSantaGuest>(false);
            if (santa != null)
            {
                if (!santa.AllowsTarget(target)) { attackPower = 0f; return true; }
                if (!isMeleeAttack) attackPower = 10f;
            }
            if (SubsystemMountainShelter.Protects(target, attacker)) { attackPower = 0f; return true; }
            if(attacker?.Project.FindSubsystem<SubsystemAbyssReaper>(false)?.Death?.FriendlyDamage(target,attacker)==true){attackPower=0;return true;}
            if (DomainProtected(target?.Entity.FindComponent<ComponentHealth>(false))) { attackPower=0f; return true; }
            if (AvalonProtected(target?.Entity.FindComponent<ComponentHealth>(false))) { attackPower=0f; return true; }
            ComponentPlayer attackingPlayer = attacker?.Entity.FindComponent<ComponentPlayer>(false);
            if(attackingPlayer!=null&&!SubsystemArtifactCodex.MayHold(attackingPlayer)){attackPower=0;return true;}
            if(isMeleeAttack&&SubsystemExcalibur.Equipped(attackingPlayer)&&attackingPlayer.Project.FindSubsystem<SubsystemExcalibur>(false)?.Busy(attackingPlayer)==true){attackPower=0;return false;}
            SubsystemFourSaints fourSaints = attackingPlayer?.Project.FindSubsystem<SubsystemFourSaints>(false);
            if (fourSaints != null && fourSaints.IsActionLocked(attackingPlayer)) { attackPower = 0f; return false; }
            if (isMeleeAttack && attacker is ComponentPlayer && SubsystemGungnir.Equipped((ComponentPlayer)attacker)) { attackPower = 0; return false; }
            if (fourSaints != null && attackPower > 0f)
                attackPower += FourSaintsRules.DamageBonus(SubsystemFourSaints.Wears(attackingPlayer, ClothingSlot.Legs, FourSaintsRules.BaihuIndex), fourSaints.IsAwakened(attackingPlayer));
            if (isMeleeAttack && SubsystemPoseidon.Equipped(attackingPlayer) && SubsystemPoseidon.InWater(attackingPlayer)) attackPower *= PoseidonRules.MeleeMultiplier(true);
            if (target != null && attacker != null && attacker.Project != null)
            {
                SubsystemAwakenedStormhammerBlockBehavior behavior = attacker.Project.FindSubsystem<SubsystemAwakenedStormhammerBlockBehavior>(false);
                behavior?.PrepareAwakenedMelee(target, attacker, hitPoint, ref attackPower, isMeleeAttack);
                attacker.Project.FindSubsystem<SubsystemExcalibur>(false)?.PrepareMelee(target,attackingPlayer,attackPower,isMeleeAttack);
            }
            if (CommonLib.WorkType != WorkType.Client && attackPower > 0f &&
                target?.Entity.FindComponent<ComponentMossbackTurtle>(false)?.Guarding == true)
                attackPower *= .55f;
            if (isMeleeAttack && CommonLib.WorkType != WorkType.Client && attackPower > 0f &&
                ComponentRoyalGuardModel.HasAnimalArmor(target, attacker))
                attackPower *= .30f;
            PyramidGuardianSkills.OnAttackBody(target, attacker, ref attackPower, isMeleeAttack);
            return false;
        }

        /// <inheritdoc />
        public override void OnCreatureInjure(ComponentHealth componentHealth, float amount, ComponentCreature attacker, bool ignoreInvulnerability, string cause, out bool Skip)
        {
            if (SubsystemAnubis.FriendlyFire(componentHealth, attacker) ||
                componentHealth?.Project.FindSubsystem<SubsystemAnubis>(false)?.ProtectsBoss(componentHealth) == true)
            {
                Skip = true;
                return;
            }
            if (ComponentAnubisChase.LimitExecution(componentHealth, amount, attacker, ignoreInvulnerability, cause))
            {
                Skip = true;
                return;
            }
            if (PyramidGuardianSkills.FriendlyHit(attacker, componentHealth?.Entity)) { Skip = true; return; }
            if (SubsystemMountainShelter.Protects(componentHealth?.Entity.FindComponent<ComponentBody>(false), attacker)) { Skip = true; return; }
            if (componentHealth?.Project.FindSubsystem<SubsystemHomeFurniture>(false)?.ProtectBedTemperature(componentHealth, attacker, ignoreInvulnerability, cause) == true) { Skip=true; return; }
            var death=componentHealth?.Project.FindSubsystem<SubsystemAbyssReaper>(false)?.Death;
            if(death?.FriendlyDamage(componentHealth.Entity.FindComponent<ComponentBody>(false),attacker)==true){Skip=true;return;}
            death?.NoteAttack(componentHealth,attacker);
            if (DomainProtected(componentHealth)) { Skip=true; return; }
            if (AvalonProtected(componentHealth)) { Skip=true; return; }
            if (componentHealth?.Project.FindSubsystem<SubsystemAbyssReaper>(false)?.Space?.ProtectFall(componentHealth,attacker,ignoreInvulnerability,cause)==true) { Skip=true; return; }
            if (SubsystemPoseidon.BlocksDrowning(componentHealth, attacker, cause)) { Skip = true; return; }
            Skip = componentHealth?.Project.FindSubsystem<SubsystemFourSaints>(false)?.HandleInjury(componentHealth, amount, attacker, ignoreInvulnerability, cause) == true;
        }

        private static bool DomainProtected(ComponentHealth health)
            => health?.Project.FindSubsystem<SubsystemAbyssReaper>(false)?.Horizon?.Protects(health)==true;

        private static bool AvalonProtected(ComponentHealth health)
            => health?.Project.FindSubsystem<SubsystemExcalibur>(false)?.Protects(health)==true;

        /// <inheritdoc />
        public override void AttackPowerParameter(ComponentBody target, ComponentCreature attacker, Vector3 hitPoint, Vector3 hitDirection, ref float impulseFactor, ref float stunTimeFactor, ref bool recalculate)
        {
            if (PyramidGuardianSkills.FriendlyHit(attacker, target?.Entity) || SubsystemMountainShelter.Protects(target, attacker)
                || DomainProtected(target?.Entity.FindComponent<ComponentHealth>(false)) || AvalonProtected(target?.Entity.FindComponent<ComponentHealth>(false))
                || ComponentRoyalGuardModel.HasAnimalArmor(target, attacker))
            { impulseFactor=0; stunTimeFactor=0; recalculate=false; }
        }

        /// <inheritdoc />
        public override void UpdateInput(ComponentInput componentInput, WidgetInput widgetInput)
        {
            ComponentPlayer player = componentInput?.m_componentPlayer;
            if (player != null && player.Project.FindSubsystem<SubsystemAnubis>(false)?.LocksInput(player) == true)
            {
                componentInput.m_playerInput.Move = Vector3.Zero;
                componentInput.m_playerInput.SneakMove = Vector3.Zero;
                componentInput.m_playerInput.Jump = false;
                componentInput.m_playerInput.Hit = null;
                componentInput.m_playerInput.Dig = null;
                componentInput.m_playerInput.Aim = null;
                componentInput.m_playerInput.Interact = null;
                return;
            }
            player?.Project.FindSubsystem<SubsystemCastleGuardRoutes>(false)?.HandleInput(componentInput, player);
            player?.Project.FindSubsystem<SubsystemHomeFurniture>(false)?.HandleSeatInput(player);
            SubsystemFourSaints runtime = player?.Project.FindSubsystem<SubsystemFourSaints>(false);
            if (player != null && Terrain.ExtractContents(player.ComponentMiner.ActiveBlockValue) == DevouringEyeBlock.Index)
            {
                componentInput.m_playerInput.Interact = componentInput.m_playerInput.Interact ?? componentInput.m_playerInput.Hit ?? componentInput.m_playerInput.Dig;
                componentInput.m_playerInput.Hit = null;
                componentInput.m_playerInput.Dig = null;
                componentInput.m_playerInput.Aim = null;
            }
            if (runtime == null || !runtime.IsActionLocked(player)) return;
            componentInput.m_playerInput.Move = Vector3.Zero;
            componentInput.m_playerInput.SneakMove = Vector3.Zero;
            componentInput.m_playerInput.Jump = false;
            componentInput.m_playerInput.Hit = null;
            componentInput.m_playerInput.Dig = null;
            componentInput.m_playerInput.Aim = null;
            componentInput.m_playerInput.Interact = null;
        }

        /// <inheritdoc />
        public override void SubsystemUpdate(float dt)
        {
            GameManager.Project?.FindSubsystem<SubsystemPyramid>(false)?.AfterNativeUpdates();
            StormhammerVisuals.Update();
            // Register native wildlife after project loading; native updates own all spawning.
            CreatureWorldSpawn.Update();
            DeathAuthorityRuntime.AfterNativeUpdates();
            GameManager.Project?.FindSubsystem<SubsystemHomeFurniture>(false)?.AfterSeatUpdates();
            GameManager.Project?.FindSubsystem<SubsystemHomeFurniture>(false)?.UpdateBedInsulation();
            HelicopterCockpit.UpdateViews(GameManager.Project);
        }

        /// <inheritdoc />
        public override void GuiUpdate(ComponentGui componentGui)
        {
            componentGui?.m_componentPlayer?.Project.FindSubsystem<SubsystemAnubis>(false)?.UpdateHud(componentGui);
            if (componentGui != null) ChefControls.Update(componentGui);
            SantaCargoWidget.UpdatePrompt(componentGui);
            componentGui?.m_componentPlayer?.Project.FindSubsystem<SubsystemCastleGuardRoutes>(false)?.TickGui(componentGui);
            componentGui?.m_componentPlayer?.Project.FindSubsystem<SubsystemBlueprintArtifact>(false)?.TickGui(componentGui);
            SubsystemSuspendedItem.AdaptGui(componentGui);
            SubsystemHomeFurniture.AdaptGui(componentGui);
            componentGui?.m_componentPlayer?.Project.FindSubsystem<SubsystemHomeFurniture>(false)?.SeatGui(componentGui);
            componentGui?.m_componentPlayer?.Project.FindSubsystem<SubsystemAbyssReaper>(false)?.TickGui(componentGui);
            componentGui?.m_componentPlayer?.Project.FindSubsystem<SubsystemDevouringEye>(false)?.Tick();
            FourSaintsClothingPreview.Update(componentGui);
            StormhammerSkillHud.Update(componentGui);
            GungnirHud.Update(componentGui);
            componentGui?.m_componentPlayer?.Project.FindSubsystem<SubsystemPoseidon>(false)?.TickGui(componentGui);
            componentGui?.m_componentPlayer?.Project.FindSubsystem<SubsystemExcalibur>(false)?.TickGui(componentGui);
            FourSaintsHud.Update(componentGui);
            componentGui?.m_componentPlayer?.Project.FindSubsystem<SubsystemOmniscientEye>(false)?.Tick(componentGui);
            componentGui?.m_componentPlayer?.Project.FindSubsystem<SubsystemFourSaints>(false)?.RefreshLocalHealthBar(componentGui.m_componentPlayer);
        }

        /// <inheritdoc />
        public override void OnModalPanelWidgetSet(ComponentGui gui, Widget Old, Widget New)
        {
            if (!(New is ClothingWidget clothing)) return;
            ClickableWidget clickable = FindClickable(clothing.m_sleepButton);
            if (clickable == null) return;
            var previous = clickable.OnClick;
            clickable.OnClick = delegate
            {
                ComponentPlayer sleeping = clothing.m_componentPlayer;
                if (sleeping?.Project.FindSubsystem<SubsystemAnubis>(false)?.BlocksSleep(sleeping) == true)
                {
                    clickable.IsClicked = false;
                    sleeping.ComponentGui?.DisplaySmallMessage("杜阿特中无法入睡", Color.White, false, false);
                    return;
                }
                if (SubsystemMountainShelter.RequestGuiSleep(clothing.m_componentPlayer))
                    clickable.IsClicked = false;
                previous?.Invoke();
            };
        }

        /// <inheritdoc />
        public override void OnPlayerDead(PlayerData playerData)
        {
            if (playerData == null) return;
            SubsystemAnubis duat = playerData.ComponentPlayer?.Project.FindSubsystem<SubsystemAnubis>(false)
                ?? GameManager.Project?.FindSubsystem<SubsystemAnubis>(false);
            duat?.HandlePlayerDead(playerData);
        }

        private static ClickableWidget FindClickable(Widget root)
        {
            if (root is BevelledButtonWidget button) return button.m_clickableWidget;
            if (root is ContainerWidget container)
            {
                foreach (Widget child in container.AllChildren)
                    if (child is ClickableWidget clickable) return clickable;
            }
            return null;
        }

        /// <inheritdoc />
        public override void OnModelAnimate(ComponentCreatureModel model, out bool skip)
        {
            skip = model?.Project.FindSubsystem<SubsystemHomeFurniture>(false)?.AnimateSeat(model) == true ||
                ComponentSantaModel.AnimateSeat(model);
        }

        /// <inheritdoc />
        public override void GuiDraw(ComponentGui gui, Camera camera, int order)
        {
            gui?.m_componentPlayer?.Project.FindSubsystem<SubsystemBlueprintArtifact>(false)?.Draw(gui,camera,order);
        }

        /// <inheritdoc />
        public override void OnModelRendererDrawExtra(SubsystemModelsRenderer modelsRenderer, ComponentModel componentModel, Camera camera, float? alphaThreshold)
        {
            QinglongCrownRenderer.Draw(componentModel, camera);
            FourSaintsArmorRenderer.Draw(componentModel, camera);
            SantaSuitRenderer.Draw(componentModel, camera);
            AwakenedStormhammerVisuals.TouchAvatar(componentModel, camera);
            FourSaintsVisuals.TouchAvatar(componentModel, camera);
        }

        /// <inheritdoc />
        public override void ModelShaderParameter(Engine.Graphics.Shader shader,Camera camera,System.Collections.Generic.List<SubsystemModelsRenderer.ModelData> modelsData,float? alphaThreshold)
        {
            // The target renderer copies DiffuseColor before DrawExtra, so apply tint before that copy.
            foreach(var data in modelsData)
            {
                var death=data.ComponentModel?.Project.FindSubsystem<SubsystemAbyssReaper>(false)?.Death;
                death?.Tint(data.ComponentModel);death?.RidingPose(data.ComponentModel,camera);
            }
        }

        /// <inheritdoc />
        /// <remarks>
        /// Mjolnir indigo and Gungnir dark-teal/gold skies are composited rather than overwriting
        /// one another. Both providers filter sky tint to the local caster; world geometry remains
        /// visible to bystanders through their authoritative event/snapshot paths.
        /// </remarks>
        public override Color ChangeSkyColor(Color oldColor, Vector3 direction, float timeOfDay, float precipitationIntensity, int temperature)
        {
            float duatBlend = GameManager.Project?.FindSubsystem<SubsystemAnubis>(false)?.LocalSkyBlend ?? 0f;
            if (duatBlend > 0f)
            {
                float duatGradient = MathUtils.Saturate(0.5f + direction.Y * 0.5f);
                Color duatSky = Color.Lerp(new Color(58, 36, 34), new Color(14, 9, 30), duatGradient);
                oldColor = Color.Lerp(oldColor, duatSky, 0.92f * duatBlend);
            }
            float stormBlend = AwakenedStormhammerVisuals.GetStormBlend();
            float stormFlash = AwakenedStormhammerVisuals.GetFlash();
            float divineBlend = GungnirSkyVisuals.GetSkyBlend();
            float divineFlash = GungnirSkyVisuals.GetFlash();
            float abyssBlend = GameManager.Project?.FindSubsystem<SubsystemAbyssReaper>(false)?.Horizon?.SkyBlend ?? 0f;
            if (stormBlend <= 0f && stormFlash <= 0f && divineBlend <= 0f && divineFlash <= 0f)
                return SeaTint(abyssBlend > 0f ? Color.Lerp(oldColor, new Color(24, 8, 37), .8f * abyssBlend) : oldColor);
            float stormGradient = MathUtils.Saturate(0.5f + direction.Y * 0.5f);
            float zenith = MathUtils.Saturate(direction.Y);
            Color storm = Color.Lerp(new Color(46, 26, 92), new Color(9, 10, 34), stormGradient);
            Color divine = Color.Lerp(new Color(92, 76, 50), new Color(10, 39, 42), zenith);
            float blend = GungnirSkyRules.Combine(stormBlend, divineBlend);
            Color effect;
            if (stormBlend > 0f && divineBlend > 0f)
                effect = Color.Lerp(storm, divine, GungnirSkyRules.DivineShare(stormBlend, divineBlend));
            else effect = divineBlend > 0f ? divine : storm;
            Color result = blend > 0f ? Color.Lerp(oldColor, effect, (divineBlend > 0f ? 0.88f : 0.93f) * blend) : oldColor;
            if (stormFlash > 0f)
            {
                Color struck = Color.Lerp(new Color(126, 158, 232), new Color(214, 232, 255), stormGradient);
                float retain = 1f - 0.55f * GungnirSkyRules.DivineShare(stormBlend, divineBlend);
                result = Color.Lerp(result, struck, 0.60f * stormFlash * retain);
            }
            if (divineFlash > 0f)
                result = Color.Lerp(result, Color.Lerp(new Color(238, 203, 132), new Color(255, 255, 239), zenith), 0.72f * divineFlash);

            return SeaTint(abyssBlend > 0f ? Color.Lerp(result, new Color(24, 8, 37), .8f * abyssBlend) : result);
        }

        private static Color SeaTint(Color color)
        {
            float blend=GameManager.Project?.FindSubsystem<SubsystemPoseidon>(false)?.LocalDomainBlend??0;
            return blend>0?Color.Lerp(color,new Color(17,76,138),.78f*blend):color;
        }

        /// <inheritdoc />
        /// <remarks>Underwater/magma fog is untouched. Artifact fog shares the same explicit blend as the sky.</remarks>
        public override void ViewFogColor(float viewUnderWaterDepth, float viewUnderMagmaDepth, ref Color viewFogColor)
        {
            if (viewUnderWaterDepth > 0f || viewUnderMagmaDepth > 0f) return;
            float duatBlend = GameManager.Project?.FindSubsystem<SubsystemAnubis>(false)?.LocalSkyBlend ?? 0f;
            if (duatBlend > 0f)
                viewFogColor = Color.Lerp(viewFogColor, new Color(76, 65, 98), 0.76f * duatBlend);
            float stormBlend = AwakenedStormhammerVisuals.GetStormBlend();
            float stormFlash = AwakenedStormhammerVisuals.GetFlash();
            float divineBlend = GungnirSkyVisuals.GetSkyBlend();
            float divineFlash = GungnirSkyVisuals.GetFlash();
            float blend = GungnirSkyRules.Combine(stormBlend, divineBlend);
            if (blend > 0f)
            {
                Color stormFog = new Color(22, 26, 62);
                Color divineFog = new Color(31, 48, 44);
                Color effect = stormBlend > 0f && divineBlend > 0f
                    ? Color.Lerp(stormFog, divineFog, GungnirSkyRules.DivineShare(stormBlend, divineBlend))
                    : divineBlend > 0f ? divineFog : stormFog;
                viewFogColor = Color.Lerp(viewFogColor, effect, (divineBlend > 0f ? 0.76f : 0.84f) * blend);
            }
            if (stormFlash > 0f) viewFogColor = Color.Lerp(viewFogColor, new Color(96, 122, 186), 0.42f * stormFlash * MathUtils.Max(stormBlend, 0.35f));
            if (divineFlash > 0f) viewFogColor = Color.Lerp(viewFogColor, new Color(226, 205, 151), 0.48f * divineFlash);
            viewFogColor = SeaTint(viewFogColor);
        }

        /// <inheritdoc />
        public override void SaveSettings(XElement element)
        {
            element.SetAttributeValue("SCIEPortQinglongCrownV3Preview", QinglongCrownRenderer.PreviewEnabled);
            element.SetAttributeValue("SCIEPortFourSaintsArmorV3Preview", FourSaintsArmorRenderer.PreviewEnabled);
            element.SetAttributeValue("SCIEPortFourSaintsArmorDiagnostics", FourSaintsArmorRenderer.Diagnostics);
            element.SetAttributeValue("SCIEPortQinglongCrownDiagnostics", QinglongCrownRenderer.Diagnostics);
            element.SetAttributeValue("SCIEPortStormhammerVfxQuality", StormhammerOptions.Quality.ToString());
            element.SetAttributeValue("SCIEPortReducedLightningFlashes", StormhammerOptions.ReducedFlashes);
            element.SetAttributeValue("SCIEPortStormhammerCameraShake", StormhammerOptions.CameraShake);
            element.SetAttributeValue("SCIEPortStormhammerDiagnostics", StormhammerOptions.Diagnostics);
            element.SetAttributeValue("SCIEPortFortressDiagnostics", FortressOptions.Diagnostics);
            element.SetAttributeValue("SCIEPortFortressQuality", FortressOptions.Quality.ToString());
        }

        /// <inheritdoc />
        public override void LoadSettings(XElement element)
        {
            StormhammerEffectQuality quality;
            XAttribute qualityAttribute = element.Attribute("SCIEPortStormhammerVfxQuality");
            if (qualityAttribute != null && SCIEPort.Compatibility.LegacyParsing.TryEnum(qualityAttribute.Value, true, out quality)) StormhammerOptions.Quality = quality;
            bool value;
            XAttribute armorPreview = element.Attribute("SCIEPortFourSaintsArmorV3Preview");
            if (armorPreview != null && SCIEPort.Compatibility.LegacyParsing.TryBoolean(armorPreview.Value, out value)) FourSaintsArmorRenderer.PreviewEnabled = value;
            XAttribute armorDiagnostics = element.Attribute("SCIEPortFourSaintsArmorDiagnostics");
            if (armorDiagnostics != null && SCIEPort.Compatibility.LegacyParsing.TryBoolean(armorDiagnostics.Value, out value)) FourSaintsArmorRenderer.Diagnostics = value;
            XAttribute crownPreview = element.Attribute("SCIEPortQinglongCrownV3Preview");
            if (crownPreview != null && SCIEPort.Compatibility.LegacyParsing.TryBoolean(crownPreview.Value, out value)) QinglongCrownRenderer.PreviewEnabled = value;
            XAttribute crownDiagnostics = element.Attribute("SCIEPortQinglongCrownDiagnostics");
            if (crownDiagnostics != null && SCIEPort.Compatibility.LegacyParsing.TryBoolean(crownDiagnostics.Value, out value)) QinglongCrownRenderer.Diagnostics = value;
            XAttribute flashes = element.Attribute("SCIEPortReducedLightningFlashes");
            if (flashes != null && SCIEPort.Compatibility.LegacyParsing.TryBoolean(flashes.Value, out value)) StormhammerOptions.ReducedFlashes = value;
            XAttribute shake = element.Attribute("SCIEPortStormhammerCameraShake");
            if (shake != null && SCIEPort.Compatibility.LegacyParsing.TryBoolean(shake.Value, out value)) StormhammerOptions.CameraShake = value;
            XAttribute diagnostics = element.Attribute("SCIEPortStormhammerDiagnostics");
            if (diagnostics != null && SCIEPort.Compatibility.LegacyParsing.TryBoolean(diagnostics.Value, out value)) StormhammerOptions.Diagnostics = value;
            XAttribute fortressDiagnostics = element.Attribute("SCIEPortFortressDiagnostics");
            if (fortressDiagnostics != null && SCIEPort.Compatibility.LegacyParsing.TryBoolean(fortressDiagnostics.Value, out value)) FortressOptions.Diagnostics = value;
            FortressQuality fortressQuality;
            XAttribute fortressQualityAttribute = element.Attribute("SCIEPortFortressQuality");
            if (fortressQualityAttribute != null && SCIEPort.Compatibility.LegacyParsing.TryEnum(fortressQualityAttribute.Value, true, out fortressQuality)) FortressOptions.Quality = fortressQuality;
        }

        /// <inheritdoc />
        public override void BlocksInitalized()
        {
            // The `.clo` merge can silently drop entries (load order, one unreadable asset), which
            // left some or all Four Saints outfits missing from the clothing tab. Register whatever
            // the `.clo` did not deliver, one guarded item at a time.
            try
            {
                FourSaintsClothing.EnsureRegistered();
            }
            catch (System.Exception exception)
            {
                Log.Error("[SCIEPort] Four Saints clothing registration failed: " + exception);
            }
            SantaSuit.EnsureRegistered(Entity);
            PortInventoryCatalog.Initialize();
        }

    }
}
