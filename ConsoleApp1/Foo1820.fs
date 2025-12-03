namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1820 = Foo of Foo1819 | Bar

[<RequireQualifiedAccess>]
module Foo1820 =
    let foo: Foo1820 = Foo1820.Foo Foo1819.foo
