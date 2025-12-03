namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6819 = Foo of Foo6818 | Bar

[<RequireQualifiedAccess>]
module Foo6819 =
    let foo: Foo6819 = Foo6819.Foo Foo6818.foo
