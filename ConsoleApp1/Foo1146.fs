namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1146 = Foo of Foo1145 | Bar

[<RequireQualifiedAccess>]
module Foo1146 =
    let foo: Foo1146 = Foo1146.Foo Foo1145.foo
