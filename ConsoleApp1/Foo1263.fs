namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1263 = Foo of Foo1262 | Bar

[<RequireQualifiedAccess>]
module Foo1263 =
    let foo: Foo1263 = Foo1263.Foo Foo1262.foo
