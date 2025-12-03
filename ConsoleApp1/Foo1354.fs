namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1354 = Foo of Foo1353 | Bar

[<RequireQualifiedAccess>]
module Foo1354 =
    let foo: Foo1354 = Foo1354.Foo Foo1353.foo
