# Capturador

## OCR del Hospital Bicentenario

La pantalla busca `ocrmypdf.exe` al iniciar el procesamiento en las instalaciones habituales de Python del usuario, incluidas las de `AppData\Local\Python\pythoncore-*`, en Program Files y en las carpetas del PATH. Si no lo encuentra, muestra las ubicaciones revisadas. También se puede agregar la carpeta `Scripts` que contiene el ejecutable al PATH del usuario y reiniciar Capturador.

OCRmyPDF y sus dependencias, incluido Tesseract con el idioma español, deben estar instalados en el equipo que procesa los archivos. Al distribuir una actualización, reemplazar la aplicación utilizada por el cliente con la versión compilada actualizada.