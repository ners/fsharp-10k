namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1379 = Foo of Foo1378 | Bar

[<RequireQualifiedAccess>]
module Foo1379 =
    let foo: Foo1379 = Foo1379.Foo Foo1378.foo
