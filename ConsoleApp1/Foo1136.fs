namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1136 = Foo of Foo1135 | Bar

[<RequireQualifiedAccess>]
module Foo1136 =
    let foo: Foo1136 = Foo1136.Foo Foo1135.foo
