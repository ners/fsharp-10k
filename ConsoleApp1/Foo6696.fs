namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6696 = Foo of Foo6695 | Bar

[<RequireQualifiedAccess>]
module Foo6696 =
    let foo: Foo6696 = Foo6696.Foo Foo6695.foo
