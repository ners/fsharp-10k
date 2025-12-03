namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3360 = Foo of Foo3359 | Bar

[<RequireQualifiedAccess>]
module Foo3360 =
    let foo: Foo3360 = Foo3360.Foo Foo3359.foo
