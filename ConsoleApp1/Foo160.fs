namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo160 = Foo of Foo159 | Bar

[<RequireQualifiedAccess>]
module Foo160 =
    let foo: Foo160 = Foo160.Foo Foo159.foo
