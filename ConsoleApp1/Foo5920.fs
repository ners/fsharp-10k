namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5920 = Foo of Foo5919 | Bar

[<RequireQualifiedAccess>]
module Foo5920 =
    let foo: Foo5920 = Foo5920.Foo Foo5919.foo
