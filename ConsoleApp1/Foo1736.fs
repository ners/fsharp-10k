namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1736 = Foo of Foo1735 | Bar

[<RequireQualifiedAccess>]
module Foo1736 =
    let foo: Foo1736 = Foo1736.Foo Foo1735.foo
