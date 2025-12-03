namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3160 = Foo of Foo3159 | Bar

[<RequireQualifiedAccess>]
module Foo3160 =
    let foo: Foo3160 = Foo3160.Foo Foo3159.foo
