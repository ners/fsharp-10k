namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3090 = Foo of Foo3089 | Bar

[<RequireQualifiedAccess>]
module Foo3090 =
    let foo: Foo3090 = Foo3090.Foo Foo3089.foo
