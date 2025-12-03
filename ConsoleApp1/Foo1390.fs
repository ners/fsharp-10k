namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1390 = Foo of Foo1389 | Bar

[<RequireQualifiedAccess>]
module Foo1390 =
    let foo: Foo1390 = Foo1390.Foo Foo1389.foo
