namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1369 = Foo of Foo1368 | Bar

[<RequireQualifiedAccess>]
module Foo1369 =
    let foo: Foo1369 = Foo1369.Foo Foo1368.foo
