// Điểm vào script của giao diện. Module chép nguyên văn từ redriverco (commit d8fdd6e); module riêng của website sự kiện
// thêm ở dưới. Nội dung trang vẫn đọc được khi script không chạy.
import { initAnchors } from "./anchors";
import { initBooking } from "./booking";
import { initContact } from "./contact";
import { initCopy } from "./copy";
import { initCountUp } from "./count-up";
import { initCountdowns } from "./countdown";
import { initDrawer } from "./drawer";
import { initHeader } from "./header";
import { initHeroVideo } from "./hero-video";
import { initHome } from "./home";
import { initGalleries } from "./lightbox";
import { initMap, initMapOnDemand } from "./map";
import { initMegaMenu } from "./mega";
import { initMotion } from "./motion";
import { initVideos } from "./video";

document.documentElement.classList.add("js");
initHeader();
initMegaMenu();
initDrawer();
initGalleries();
initVideos();
initHome();
initCountUp();
initHeroVideo();
initAnchors();
initCopy();
initMap();
initMapOnDemand();
initContact();
initBooking();
initMotion();
initCountdowns();
