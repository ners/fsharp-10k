namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1731 = Foo of Foo1730 | Bar

[<RequireQualifiedAccess>]
module Foo1731 =
    let foo: Foo1731 = Foo1731.Foo Foo1730.foo
