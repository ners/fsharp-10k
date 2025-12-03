namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3395 = Foo of Foo3394 | Bar

[<RequireQualifiedAccess>]
module Foo3395 =
    let foo: Foo3395 = Foo3395.Foo Foo3394.foo
