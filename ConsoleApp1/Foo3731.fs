namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3731 = Foo of Foo3730 | Bar

[<RequireQualifiedAccess>]
module Foo3731 =
    let foo: Foo3731 = Foo3731.Foo Foo3730.foo
