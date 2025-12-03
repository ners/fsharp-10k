namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1899 = Foo of Foo1898 | Bar

[<RequireQualifiedAccess>]
module Foo1899 =
    let foo: Foo1899 = Foo1899.Foo Foo1898.foo
