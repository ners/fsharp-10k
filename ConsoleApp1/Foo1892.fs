namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1892 = Foo of Foo1891 | Bar

[<RequireQualifiedAccess>]
module Foo1892 =
    let foo: Foo1892 = Foo1892.Foo Foo1891.foo
