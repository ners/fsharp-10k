namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3159 = Foo of Foo3158 | Bar

[<RequireQualifiedAccess>]
module Foo3159 =
    let foo: Foo3159 = Foo3159.Foo Foo3158.foo
