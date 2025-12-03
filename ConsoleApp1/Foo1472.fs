namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1472 = Foo of Foo1471 | Bar

[<RequireQualifiedAccess>]
module Foo1472 =
    let foo: Foo1472 = Foo1472.Foo Foo1471.foo
