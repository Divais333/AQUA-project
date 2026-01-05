const convecotrs = {
    PxToVW(px) {
        return (px / window.innerWidth) * 100;
    },
    PxToVH(px) {
        return (px / window.innerHeight) * 100;
    }
  }