namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4247 = Foo of Foo4246 | Bar

[<RequireQualifiedAccess>]
module Foo4247 =
    let foo: Foo4247 = Foo4247.Foo Foo4246.foo
