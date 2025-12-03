namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1612 = Foo of Foo1611 | Bar

[<RequireQualifiedAccess>]
module Foo1612 =
    let foo: Foo1612 = Foo1612.Foo Foo1611.foo
