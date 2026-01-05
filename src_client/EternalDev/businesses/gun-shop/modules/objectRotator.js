import CustomEvent from "../../../../utils/customEvents/eventsHandler";

export default new class CameraObjectRotation {
    rotateInfo = null;
    isDebug = false;

    gameplayCamera = mp.cameras.new("gameplay")

    constructor() {
        CustomEvent.register("render", () => {
            if (this.rotateInfo) {
                this.rotateRender();
            }
        });
    
        CustomEvent.register("e-dev.object-rotator.toggle", (e) => {
            if (this.rotateInfo) {
                this.rotateInfo.renderToggled = e;
            }
        });
    }

    startRotation(options) {
        this.rotateInfo = {
            camera: null,
            target: null,
            targetCoords: null,
            rotateEntity: false,
            rotateEntityPitch: false,
            changeRadius: true,
            movePointAt: false,
            xMult: 3,
            yMult: 3,
            radius: 5,
            minRadius: 1,
            maxRadius: 10,
            polarAngleDeg: 90,
            azimuthAngleDeg: 0,
            polarMin: 90,
            polarMax: 140,
            zOffsetMin: -0.8,
            zOffsetMax: 0.8,
            zStartOffset: 0,
            renderToggled: false,
            positionOffset: null,
            ...options
        };

        if (this.rotateInfo.target) {
            this.rotateInfo.targetCoords = this.rotateInfo.target.getCoords(true);
            this.rotateInfo.targetBaseCoords = this.rotateInfo.target.getCoords(true);

            if (this.rotateInfo.positionOffset) {
                const { x, y, z } = this.rotateInfo.positionOffset;
                this.rotateInfo.targetCoords = new mp.Vector3(
                    this.rotateInfo.targetCoords.x + x,
                    this.rotateInfo.targetCoords.y + y,
                    this.rotateInfo.targetCoords.z + z
                );
                this.rotateInfo.targetBaseCoords = new mp.Vector3(
                    this.rotateInfo.targetBaseCoords.x + x,
                    this.rotateInfo.targetBaseCoords.y + y,
                    this.rotateInfo.targetBaseCoords.z + z
                );
            }
        }

        if (!this.rotateInfo.camera) {
            this.rotateInfo.camera = this.camera || mp.cameras.new("default", this.gameplayCamera.getCoord(), this.gameplayCamera.getRot(2), this.fov);
            this.camera = this.rotateInfo.camera;

            const cameraCoord = this.rotateInfo.camera.getCoord();
            const targetCoord = this.rotateInfo.targetCoords;

            if (!options.radius) {
                this.rotateInfo.radius = this.getDistance(cameraCoord, targetCoord);
            }

            if (this.getSquaredDistance(cameraCoord, targetCoord) > 0) {
                const angles = this.world3DToPolar3D(targetCoord, cameraCoord);
                if (!options.polarAngleDeg) {
                    this.rotateInfo.polarAngleDeg = angles.polar;
                }
                if (!options.azimuthAngleDeg) {
                    this.rotateInfo.azimuthAngleDeg = angles.azimuth;
                }
            }
        }

        this.rotateInfo.radius = Math.max(this.rotateInfo.minRadius, Math.min(this.rotateInfo.radius, this.rotateInfo.maxRadius));
        this.rotateInfo.targetCoords.z += this.rotateInfo.zStartOffset;

        const interpolateTime = this.rotateInfo.interpolateTime || 3000;
        mp.game.cam.renderScriptCams(true, false, interpolateTime, true, false);

        this.rotateCameraUpdate();
        this.rotateRender();
    }

    isRotation() {
        return !!this.rotateInfo;
    }

    stopRotation(duration = 0, destroyCamera = false) {
        if (this.rotateInfo) {
            mp.game.cam.renderScriptCams(false, false, duration, true, false);
    
            if (destroyCamera && this.rotateInfo.camera && mp.cameras.exists(this.rotateInfo.camera)) {
                this.rotateInfo.camera.destroy();
                delete this.camera;
            }
    
            delete this.rotateInfo;
        }
    }
    
    rotateRender() {
        if (!this.rotateInfo || !this.rotateInfo.renderToggled) return;
    
        const controlX = mp.game.controls.getDisabledControlNormal(0, 1);
        const controlY = mp.game.controls.getDisabledControlNormal(0, 2);
    
        if (this.rotateInfo.changeRadius) {
            if (mp.game.controls.isDisabledControlPressed(2, 241)) {
                this.rotateInfo.radius -= this.rotateInfo.changeRadiusValue;
                this.rotateInfo.radius = Math.max(this.rotateInfo.radius, this.rotateInfo.minRadius);
                this.rotateCameraUpdate();
            }
    
            if (mp.game.controls.isDisabledControlPressed(2, 242)) {
                this.rotateInfo.radius += this.rotateInfo.changeRadiusValue;
                this.rotateInfo.radius = Math.min(this.rotateInfo.radius, this.rotateInfo.maxRadius);
                this.rotateCameraUpdate();
            }
        }
    
        if (mp.game.controls.isDisabledControlPressed(2, 238) && this.rotateInfo.movePointAt) {
            const maxZ = this.rotateInfo.targetBaseCoords.z + this.rotateInfo.zOffsetMax;
            const minZ = this.rotateInfo.targetBaseCoords.z + this.rotateInfo.zOffsetMin;
            let newZ = this.rotateInfo.targetCoords.z + controlY * this.rotateInfo.yMult * 0.1;
    
            newZ = Math.min(maxZ, Math.max(newZ, minZ));
            this.rotateInfo.targetCoords.z = newZ;
            this.rotateCameraUpdate();
        }
    
        if (mp.game.controls.isDisabledControlPressed(2, 237)) {
            if (this.rotateInfo.rotateEntity) {
                const currentRotation = this.rotateInfo.target.getRotation(2);
                let newPitch = currentRotation.x;
                const newYaw = currentRotation.z + controlX * this.rotateInfo.xMult * 10;
    
                if (this.rotateInfo.rotateEntityPitch) {
                    newPitch += controlY * this.rotateInfo.yMult * 10;
                    newPitch = Math.max(-90, Math.min(newPitch, 90));
                }
    
                this.rotateInfo.target.setRotation(newPitch, currentRotation.y, newYaw, 2, true);
                if (this.rotateInfo.target.type === "player") {
                    this.rotateInfo.target.setHeading(newYaw);
                }
            } else {
                const newAzimuth = this.fixAngle(this.rotateInfo.azimuthAngleDeg - controlX * this.rotateInfo.xMult * 10);
                const newPolar = this.fixAngle(this.rotateInfo.polarAngleDeg + controlY * this.rotateInfo.yMult * 10);
    
                this.rotateInfo.azimuthAngleDeg = newAzimuth;
                this.rotateInfo.polarAngleDeg = Math.max(this.rotateInfo.polarMin, Math.min(newPolar, this.rotateInfo.polarMax));
            }
    
            this.rotateCameraUpdate();
        }
    
        if (this.isDebug) {
            if (mp.keys.isDown(81) || mp.keys.isDown(69)) {
                this.rotateInfo.radius += mp.keys.isDown(81) ? -0.1 : 0.1;
                this.rotateCameraUpdate();
            }
    
            if (mp.keys.isDown(38) || mp.keys.isDown(40)) {
                this.rotateInfo.polarAngleDeg += mp.keys.isDown(38) ? -1 : 1;
                this.rotateCameraUpdate();
            }
    
            if (mp.keys.isDown(37) || mp.keys.isDown(39)) {
                this.rotateInfo.azimuthAngleDeg += mp.keys.isDown(37) ? -1 : 1;
                this.rotateCameraUpdate();
            }
    
            mp.game.graphics.drawText(
                `radius: ${this.rotateInfo.radius}\nazimuthAngleDeg: ${this.rotateInfo.azimuthAngleDeg}\npolarAngleDeg: ${this.rotateInfo.polarAngleDeg}`,
                [0.5, 0.75],
                {
                    font: 4,
                    color: [255, 255, 255, 200],
                    scale: [0.5, 0.5],
                    outline: true
                }
            );
        }
    }

    rotateCameraUpdate() {
        const polarAngle = this.rotateInfo.movePointAt ? 90 : this.rotateInfo.polarAngleDeg;
        const radius = this.rotateInfo.radius;
        const targetCoords = this.rotateInfo.targetCoords;
    
        const cameraPosition = this.polar3DToWorld3D(targetCoords, -radius, this.rotateInfo.azimuthAngleDeg, polarAngle);
        
        this.rotateInfo.camera.setCoord(cameraPosition.x, cameraPosition.y, cameraPosition.z);
        this.rotateInfo.camera.pointAtCoord(targetCoords.x, targetCoords.y, targetCoords.z);
    }

    getSquaredDistance(pointA, pointB) {
        return (pointA.x - pointB.x) ** 2 + (pointA.y - pointB.y) ** 2 + (pointA.z - pointB.z) ** 2;
    }

    getDistance(pointA, pointB) {
        return Math.hypot(pointA.x - pointB.x, pointA.y - pointB.y, pointA.z - pointB.z);
    }

    polar3DToWorld3D(origin, distance, azimuthAngle, polarAngle) {
        const azimuthRad = azimuthAngle * Math.PI / 180;
        const polarRad = polarAngle * Math.PI / 180;

        const xOffset = distance * (Math.sin(polarRad) * Math.cos(azimuthRad));
        const yOffset = distance * (Math.sin(polarRad) * Math.sin(azimuthRad));
        const zOffset = distance * Math.cos(polarRad);

        return new mp.Vector3(origin.x + xOffset, origin.y + yOffset, origin.z + zOffset);
    }

    world3DToPolar3D(point, referencePoint) {
        const toDegrees = radians => 180 * radians / Math.PI;
        const distance = this.getDistance(point, referencePoint);
        const deltaX = point.x - referencePoint.x;
        const deltaY = point.y - referencePoint.y;
        const deltaZ = point.z - referencePoint.z;

        return {
            radius: distance,
            azimuth: this.fixAngle(toDegrees(Math.atan2(deltaY, deltaX))),
            polar: this.fixAngle(toDegrees(Math.acos(deltaZ / distance)))
        };
    }

    fixAngle(angle) {
        while (angle >= 360) angle -= 360;
        while (angle < 0) angle += 360;
        return angle;
    }
}