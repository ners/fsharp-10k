namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1812 = Foo of Foo1811 | Bar

[<RequireQualifiedAccess>]
module Foo1812 =
    let foo: Foo1812 = Foo1812.Foo Foo1811.foo
