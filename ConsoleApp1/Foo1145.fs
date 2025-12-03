namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1145 = Foo of Foo1144 | Bar

[<RequireQualifiedAccess>]
module Foo1145 =
    let foo: Foo1145 = Foo1145.Foo Foo1144.foo
