namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1649 = Foo of Foo1648 | Bar

[<RequireQualifiedAccess>]
module Foo1649 =
    let foo: Foo1649 = Foo1649.Foo Foo1648.foo
