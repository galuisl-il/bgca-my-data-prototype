console.log("Proxy target 2:", process.env["services__mydataback__https__0"] || process.env["services__mydataback__http__0"]);

//const proxyConfig = {
//  "/api": {
//    "target": process.env["services__mydataback__https__0"] || process.env["services__mydataback__http__0"],
//    "secure": process.env["NODE_ENV"] !== "development",

//    "changeOrigin": true
//  }
//};

//module.exports = proxyConfig;
module.exports = {
  "/api": {
    "target": process.env["services__mydataback__https__0"] || process.env["services__mydataback__http__0"],
    "secure": process.env["NODE_ENV"] !== "development"
  }
}
