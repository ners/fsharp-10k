namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1140 = Foo of Foo1139 | Bar

[<RequireQualifiedAccess>]
module Foo1140 =
    let foo: Foo1140 = Foo1140.Foo Foo1139.foo
