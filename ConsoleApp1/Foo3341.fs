namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3341 = Foo of Foo3340 | Bar

[<RequireQualifiedAccess>]
module Foo3341 =
    let foo: Foo3341 = Foo3341.Foo Foo3340.foo
