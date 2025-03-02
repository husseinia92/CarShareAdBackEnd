<p style="font-size: 22px; font-family: Arial, sans-serif;  color: #00044a;">
	<strong>Hello {{model.name}},</strong>
</p>
<p style="font-size: 18px; font-family: Arial, sans-serif;  color: #666; margin-top: 20px; margin-bottom: 20px;">
	Your advertisement ({{model.adname}}) is starting now.
</p>
<p style="font-size: 18px; font-family: Arial, sans-serif;  color: #666;">
	You can check live updates through our dashboard at:
</p>
<p style="font-size: 18px; font-family: Arial, sans-serif;  color: #666;">
	{{model.adurl}}
</p>
<table border="0" width="100%" align="center" cellpadding="0" cellspacing="0">
       <tr style="display:none;">
           <td align="center">
                <img src="{{model.advylogo}}" alt="Logo" width="175" height="175">
           </td>
       </tr>
        <tr>
            <td align="center">
                &copy; {{model.currentyear}} Advytech
            </td>
       </tr>
</table>
                           
