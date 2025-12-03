namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1387 = Foo of Foo1386 | Bar

[<RequireQualifiedAccess>]
module Foo1387 =
    let foo: Foo1387 = Foo1387.Foo Foo1386.foo
