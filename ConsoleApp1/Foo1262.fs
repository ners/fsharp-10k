namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1262 = Foo of Foo1261 | Bar

[<RequireQualifiedAccess>]
module Foo1262 =
    let foo: Foo1262 = Foo1262.Foo Foo1261.foo
