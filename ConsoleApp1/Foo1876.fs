namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1876 = Foo of Foo1875 | Bar

[<RequireQualifiedAccess>]
module Foo1876 =
    let foo: Foo1876 = Foo1876.Foo Foo1875.foo
