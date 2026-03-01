const rsa_component = (() => {
    // PEM encoded X.509 key
    const publicKey =
        `-----BEGIN PUBLIC KEY-----
       MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAonWb4FuA3YqbRoYxaqdy
ZPnbWz0mUh3Ab/XFsmHrC46eE9sQK8JCbxU/SMYVOknboOquy1AkvZC5TIIVY+aD
PhWpfbMkxA1fXrPzUwk+47uA49L/WzvhT2g6c6zFZfL2V9G0sUdh/Jz8yWjACEmL
2gdZPHW4tIY4/sDkSqhvZD5JjQ44nr0jVPtzLoVK4kHFULO1wb30A5jwaLkFJwMO
tJKjPyvJL9c64ZQgtgc1LgfsX9w8qVg72lEQS73N0GZ4lVTonrj4/tKNdyf4YtU5
NkvwgAJ+FtRsh7gxnwIci2vwveOz7GsMBfeeCKiu+0Jnte5XpXKqQ2fH8yfA/Fxu
4QIDAQAB
-----END PUBLIC KEY-----`;

    const publicKey2 =
        `-----BEGIN PUBLIC KEY-----
       MIIBIDANBgkqhkiG9w0BAQEFAAOCAQ0AMIIBCAKCAQEAn6HMhRVuLYEbHnISIM3cHW6Ke/2zIdHKJHZX9ym8MUYQ/oDYNhgmWnibSWoPl+xKzJ92S94FnvATdE3f4o8qRiXky6o7WDFt6aQKoAnhXj3oToa3ZbUDxkSkUg3oeVM4py/weT4n+lHsDdtPCX7fSqtlhH6pQkRH1sZd8dfyKWBZBvte2c73wGNiF9eP3h1WA0WsQMDFP7269R6tZt9sRN0SPGTxSSw6yyZ5h8VR3B4K8VeL/oL3fTFM4xvK5iONubYfcXo/z1d/NAmiKjpy5OHP8fg0Y/DtjkPRFUpw6IBon/uLcB0G51gxNvOkEGRoFEl7NmuVfMoDybseGGNlpQIBAw==
-----END PUBLIC KEY-----`;



    async function importPublicKeyAndEncrypt(plaintext) {



        try {
            const pub = await importPublicKey(publicKey);
            const encrypted = await encryptRSA(pub, new TextEncoder().encode(plaintext));
            const encryptedBase64 = window.btoa(ab2str(encrypted));
            return encryptedBase64.replace(/(.{64})/g, "$1\n");
        } catch (error) {
            console.log(error);
        }
    }

    async function importPublicKeyAndEncrypt2(plaintext) {

        try {
            const pub = await importPublicKey(publicKey2);
            const encrypted = await encryptRSA(pub, new TextEncoder().encode(plaintext));
            const encryptedBase64 = window.btoa(ab2str(encrypted));
            return encryptedBase64.replace(/(.{64})/g, "$1\n");
        } catch (error) {
            console.log(error);
        }
    }

    async function importPublicKey(spkiPem) {
        return await window.crypto.subtle.importKey(
            "spki",
            getSpkiDer(spkiPem),
            {
                name: "RSA-OAEP",
                hash: "SHA-1",
            },
            true,
            ["encrypt"]
        );
    }

    async function encryptRSA(key, plaintext) {
        let encrypted = await window.crypto.subtle.encrypt(
            {
                name: "RSA-OAEP"
            },
            key,
            plaintext
        );
        return encrypted;
    }

    function getSpkiDer(spkiPem) {
        const pemHeader = "-----BEGIN PUBLIC KEY-----";
        const pemFooter = "-----END PUBLIC KEY-----";
        var pemContents = spkiPem.substring(pemHeader.length, spkiPem.length - pemFooter.length);
        var binaryDerString = window.atob(pemContents);
        return str2ab(binaryDerString);
    }

    //
    // Helper
    //

    // https://stackoverflow.com/a/11058858
    function str2ab(str) {
        const buf = new ArrayBuffer(str.length);
        const bufView = new Uint8Array(buf);
        for (let i = 0, strLen = str.length; i < strLen; i++) {
            bufView[i] = str.charCodeAt(i);
        }
        return buf;
    }

    function ab2str(buf) {
        return String.fromCharCode.apply(null, new Uint8Array(buf));
    }





    // PEM encoded PKCS#8 key
    const privateKey =
        `-----BEGIN PRIVATE KEY-----
       MIIEowIBAAKCAQEAonWb4FuA3YqbRoYxaqdyZPnbWz0mUh3Ab/XFsmHrC46eE9sQ
K8JCbxU/SMYVOknboOquy1AkvZC5TIIVY+aDPhWpfbMkxA1fXrPzUwk+47uA49L/
WzvhT2g6c6zFZfL2V9G0sUdh/Jz8yWjACEmL2gdZPHW4tIY4/sDkSqhvZD5JjQ44
nr0jVPtzLoVK4kHFULO1wb30A5jwaLkFJwMOtJKjPyvJL9c64ZQgtgc1LgfsX9w8
qVg72lEQS73N0GZ4lVTonrj4/tKNdyf4YtU5NkvwgAJ+FtRsh7gxnwIci2vwveOz
7GsMBfeeCKiu+0Jnte5XpXKqQ2fH8yfA/Fxu4QIDAQABAoIBAH4nS6rWA2SFfHww
OnFyo88rgp4AByDe/48xT5pslQO9dJ1Aj/ca+1GdMy5EuzkvH0B+3Mr+aflWR73U
id2wo5tzYNE+aj9fjv5QSJPjaxWWhcjkEOz8u8JY0oL+166KE6cwLds37iwmj9mq
4OvOiK3+5NmhJJPyYpHYoa4jy5QP2S1gg2HCqy6PdCYEUWMntOXwSi86pHiOFMez
5/cOZ06DwJ/IpH4ccWtJUSq01rC45iIAXVQSeUakcms0vAcQk14yeXq8D29yqvbO
jeEgkGwINaFldM6qlO9FNirkNCLzmrpapVc/dqX/GO3p7bONE9ScVZhGv3w6dMVo
OAEeTC0CgYEAww3eu/TSeVuLC8bZ3MbqoBjbpZuCj39FMh32a31BjAWud9u/rn9e
OPO7ODJCEuyn6HAf4W5hFlHUvsEz2EdcdpgLp81xj/MFC+chSTWNo1Pfsa8d9Xas
7MrsNkQoJBQ/hqiYLUhc7vWIvGzUprQ+qdAQyYq5qwxBAUCtaONbJMcCgYEA1TiG
jbr5bvJtuBwTeyXsfxjr4xmRAX5IaxYA2kSorw+4aitptVqf+Z2CPjJb04cFvw5n
Qtsl7BNnyMcLFQ0wSWBZjFPA8WV+WKdA8o4bVe9/o5x8ag9+ipGPZN28B5x0bPNg
4unKv1s5zSKVDJS60JPDnhZ5rQy3NTRtXmdv1xcCgYBixQk+oBBcR5C3W/BCLa/t
dejziTWpuEavxCBd+cVRRCc+plX/5Jsvt6vcHwb6UkAMIYrjOmOLS9Cw72Bzal9V
5lQwmoWg4OxzRIzEZ4vbYsNpVEWVYIzcMz09lXHGI0Kvy3uToor8rfSZhXqBF9CL
aMK3a7ns9X2NRtUIwegLTQKBgGdG+eWsqyUSSBLlhoof1G27pIZb2+DdSjaUcdVH
bG1fL/Q9EvbE7rf5kxyNR+0teZsRXvMDM1smCx81SijoOntQMA/IgaxrfMd0PAFA
0/zMBQc6xQiaeLCl0M8KmAkXv00GledTVuFZTqYOGiP95n8hE59/Q3COuC8NNeyE
LagBAoGBALieoBP8mnS7D3KCcm4kgxcyYhYk2wpRdfh9Fx3SPfWux072Fo8aeKMW
DubslgC2hrZ8UDEwC1ynI2aOXlR6FUe/K22gvacD39vAWX6xkN4FswRfhfl5nxf0
bg3YfqB1BjfrOjqS19LqTexWp21NdKtFw0Ov+La9ltW8DlWg0uI/
-----END PRIVATE KEY-----`;



    const privateKey2 =
        `-----BEGIN PRIVATE KEY-----
      MIIEuwIBADANBgkqhkiG9w0BAQEFAASCBKUwggShAgEAAoIBAQCfocyFFW4tgRsechIgzdwdbop7/bMh0cokdlf3KbwxRhD+gNg2GCZaeJtJag+X7ErMn3ZL3gWe8BN0Td/ijypGJeTLqjtYMW3ppAqgCeFePehOhrdltQPGRKRSDeh5UzinL/B5Pif6UewN208Jft9Kq2WEfqlCREfWxl3x1/IpYFkG+17ZzvfAY2IX14/eHVYDRaxAwMU/vbr1Hq1m32xE3RI8ZPFJLDrLJnmHxVHcHgrxV4v+gvd9MUzjG8rmI425th9xej/PV380CaIqOnLk4c/x+DRj8O2OQ9EVSnDogGif+4twHQbnWDE286QQZGgUSXs2a5V8ygPJux4YY2WlAgEDAoIBABqa92uDklzq2dpoWFrM+gTnwb9U8zBNobC+Y/6G9LLhAtUVeV5ZW7m+xIw8V+6nYczFPmH6VkUoAz4M+qXChwuw+3dHCeQIPPxGAcVW+uUKUWJryTueK0u2G2MCUWmN3saH/WmKW/8Np1ekjSw/z+HHO5YVHDW2C/khD6hOqFw6dV1/MJWwFdElgAGqJxir0vswZvk1PKwukZ684sc3l79yyXaS9Drri3hPiPnIr44nle/BmlUAA7yHrKYCUQN0Or8j59FGe31u0g2bHj4UAmB3/rgLZVE0HAt/K1iKg5hrsE1lKEE3/6UZ9UG1F+8fB6lwNniJiQFZ+hw94FBi5B0CgYEA6sOx3A2/PIUX/A+AKb7vLIuvoRDBheCt/zzlSErthMR97lNo6EIZnfiR2dRUvxpSVHJpwCXRVYWgHZrdpkBGjIKePhmBaiKbl5w7qlCc1jUwits/Wn4cAWOTiT0p9SP4uIwcav/OaFIY492EgV9QD9k2ATJR+0ApdM50oIBJJLMCgYEArhJOX0nvOFRqZf5ae4snN5RzoVi/01X4Uf/MFHCkWQOuayGKT6WNWAC3adi8dWzeMuBkLdqxi4xjI2QwPpEjoLxAcnBR8Lwi+0YrQmUljmzhTMZ0ef6cQ+W1Q8ThZjIBjkOALuj+oLajjc8wkxZaKkJyMzDgZDSEslHTO7XI6EcCgYEAnIJ2krPU0wNlUrUAG9SfcwfKa2CBA+seqiiY2tyeWIL+nuJF8CwRE/sL5o2N1Lw24vbxKsPg465qvmc+btWEXaxpfrurnBcSZRLScYsTOXjLBzzU5v69VkJiW34b+MKl0F1oR1U0RYwQl+kDAOo1X+YkAMw2p4AbozRNwFWGGHcCgYB0DDQ/hp964vGZVDxSXMTPuE0WOyqM4/rhVTK4Sxg7V8mcwQbfw7OQAHpGkH2jnel3QELJPHZdCEIXmCApthfAfYBMSuFLKBdSLseBmMO0SJYzLvhRVGgtQ84tLeuZdqu0LQAfRf8Vzxez33W3ZDwcLEwiIJWYIwMhi+InzoXwLwKBgCefMBTTqbBS+rc2xp1j+tskgzPnOwaJ/ozojCmQbuvnTffYU6nHKBQ5zavRU3KUPYQmhvUYd1tfswrpNn22/Ut8BNQSdNCxMVvLBw8KLCjKB/cBDbRdMs1Poq3t8aHwTnqoNyZ+tgpyCK7Fap8NSeIJvJXDUzbfrokhz83XmT/U
-----END PRIVATE KEY-----`;



    async function importPrivateKeyAndDecrypt(ciphertextB64) {


        try {
            const priv = await importPrivateKey(privateKey);
            const decrypted = await decryptRSA(priv, str2ab(window.atob(ciphertextB64)));
            return decrypted;
        } catch (error) {
            console.log(error);
        }
    }

    async function importPrivateKeyAndDecrypt2(ciphertextB64) {


        try {
            const priv = await importPrivateKey(privateKey2);
            const decrypted = await decryptRSA(priv, str2ab(window.atob(ciphertextB64)));
            return decrypted;
        } catch (error) {
            console.log(error);
        }
    }

    async function importPrivateKey(pkcs8Pem) {
        return await window.crypto.subtle.importKey(
            "pkcs8",
            getPkcs8Der(pkcs8Pem),
            {
                name: "RSA-OAEP",
                hash: "SHA-1",
            },
            true,
            ["decrypt"]
        );
    }

    async function decryptRSA(key, ciphertext) {
        let decrypted = await window.crypto.subtle.decrypt(
            {
                name: "RSA-OAEP"
            },
            key,
            ciphertext
        );
        return new TextDecoder().decode(decrypted);
    }

    function getPkcs8Der(pkcs8Pem) {
        const pemHeader = "-----BEGIN PRIVATE KEY-----";
        const pemFooter = "-----END PRIVATE KEY-----";
        var pemContents = pkcs8Pem.substring(pemHeader.length, pkcs8Pem.length - pemFooter.length);
        var binaryDerString = window.atob(pemContents);
        return str2ab(binaryDerString);
    }


    function str2ab(str) {
        const buf = new ArrayBuffer(str.length);
        const bufView = new Uint8Array(buf);
        for (let i = 0, strLen = str.length; i < strLen; i++) {
            bufView[i] = str.charCodeAt(i);
        }
        return buf;
    }

    function ab2str(buf) {
        return String.fromCharCode.apply(null, new Uint8Array(buf));
    }

    const resultComponent = {
        importPublicKeyAndEncrypt,
        importPrivateKeyAndDecrypt,
        importPublicKeyAndEncrypt2,
        importPrivateKeyAndDecrypt2
    };

    Object.freeze(resultComponent);

    return resultComponent;
})();
