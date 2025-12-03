namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1905 = Foo of Foo1904 | Bar

[<RequireQualifiedAccess>]
module Foo1905 =
    let foo: Foo1905 = Foo1905.Foo Foo1904.foo
