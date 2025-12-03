namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1284 = Foo of Foo1283 | Bar

[<RequireQualifiedAccess>]
module Foo1284 =
    let foo: Foo1284 = Foo1284.Foo Foo1283.foo
