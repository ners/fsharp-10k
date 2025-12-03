namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1821 = Foo of Foo1820 | Bar

[<RequireQualifiedAccess>]
module Foo1821 =
    let foo: Foo1821 = Foo1821.Foo Foo1820.foo
