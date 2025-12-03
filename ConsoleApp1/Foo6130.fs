namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6130 = Foo of Foo6129 | Bar

[<RequireQualifiedAccess>]
module Foo6130 =
    let foo: Foo6130 = Foo6130.Foo Foo6129.foo
