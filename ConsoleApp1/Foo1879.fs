namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1879 = Foo of Foo1878 | Bar

[<RequireQualifiedAccess>]
module Foo1879 =
    let foo: Foo1879 = Foo1879.Foo Foo1878.foo
