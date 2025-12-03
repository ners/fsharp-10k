namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1898 = Foo of Foo1897 | Bar

[<RequireQualifiedAccess>]
module Foo1898 =
    let foo: Foo1898 = Foo1898.Foo Foo1897.foo
