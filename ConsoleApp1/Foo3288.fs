namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3288 = Foo of Foo3287 | Bar

[<RequireQualifiedAccess>]
module Foo3288 =
    let foo: Foo3288 = Foo3288.Foo Foo3287.foo
