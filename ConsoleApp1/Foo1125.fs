namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1125 = Foo of Foo1124 | Bar

[<RequireQualifiedAccess>]
module Foo1125 =
    let foo: Foo1125 = Foo1125.Foo Foo1124.foo
