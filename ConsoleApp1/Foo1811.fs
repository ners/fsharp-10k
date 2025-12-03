namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1811 = Foo of Foo1810 | Bar

[<RequireQualifiedAccess>]
module Foo1811 =
    let foo: Foo1811 = Foo1811.Foo Foo1810.foo
