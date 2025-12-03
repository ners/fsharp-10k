namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1405 = Foo of Foo1404 | Bar

[<RequireQualifiedAccess>]
module Foo1405 =
    let foo: Foo1405 = Foo1405.Foo Foo1404.foo
