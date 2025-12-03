namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5919 = Foo of Foo5918 | Bar

[<RequireQualifiedAccess>]
module Foo5919 =
    let foo: Foo5919 = Foo5919.Foo Foo5918.foo
