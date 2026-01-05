export const waitForIpl = (iplName) => new Promise(async (resolve, reject) => {
    if (mp.game.streaming.isIplActive(iplName)) {
        return resolve(true);
    }

    for (let attempt = 0; !mp.game.streaming.isIplActive(iplName) && attempt < 500; ++attempt) {
        if (attempt === 499) {
            return reject(`Ошибка isIplActive. iplName: ${iplName}`);
        }
        await global.wait(10);
    }

    return resolve(true);
})


const FACTOR_HI = 500;
const FACTOR_LO = 200;

export function waitForEntity(entity) {
    if (typeof entity !== "object")
        return Promise.resolve(true);

    if (entity.handle !== 0)
        return Promise.resolve(true);

    return new Promise(async (resolve) => {
        const WAIT_COUNT = mp.user.preferences.lowQualityAssets ? FACTOR_HI : FACTOR_LO;
        for (let i = 0; i < WAIT_COUNT && entity.handle === 0; ++i) {
            await mp.game.waitAsync(100);
        }
        resolve(true);
    });
}