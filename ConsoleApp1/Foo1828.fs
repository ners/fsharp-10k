namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1828 = Foo of Foo1827 | Bar

[<RequireQualifiedAccess>]
module Foo1828 =
    let foo: Foo1828 = Foo1828.Foo Foo1827.foo
