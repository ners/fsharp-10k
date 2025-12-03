namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1551 = Foo of Foo1550 | Bar

[<RequireQualifiedAccess>]
module Foo1551 =
    let foo: Foo1551 = Foo1551.Foo Foo1550.foo
