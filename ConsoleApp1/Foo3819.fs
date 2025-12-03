namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3819 = Foo of Foo3818 | Bar

[<RequireQualifiedAccess>]
module Foo3819 =
    let foo: Foo3819 = Foo3819.Foo Foo3818.foo
