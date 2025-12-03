namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1283 = Foo of Foo1282 | Bar

[<RequireQualifiedAccess>]
module Foo1283 =
    let foo: Foo1283 = Foo1283.Foo Foo1282.foo
