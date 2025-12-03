namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1298 = Foo of Foo1297 | Bar

[<RequireQualifiedAccess>]
module Foo1298 =
    let foo: Foo1298 = Foo1298.Foo Foo1297.foo
