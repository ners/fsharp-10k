namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3256 = Foo of Foo3255 | Bar

[<RequireQualifiedAccess>]
module Foo3256 =
    let foo: Foo3256 = Foo3256.Foo Foo3255.foo
