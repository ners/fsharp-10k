namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1570 = Foo of Foo1569 | Bar

[<RequireQualifiedAccess>]
module Foo1570 =
    let foo: Foo1570 = Foo1570.Foo Foo1569.foo
