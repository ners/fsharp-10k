namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6820 = Foo of Foo6819 | Bar

[<RequireQualifiedAccess>]
module Foo6820 =
    let foo: Foo6820 = Foo6820.Foo Foo6819.foo
