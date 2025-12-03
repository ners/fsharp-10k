namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1571 = Foo of Foo1570 | Bar

[<RequireQualifiedAccess>]
module Foo1571 =
    let foo: Foo1571 = Foo1571.Foo Foo1570.foo
