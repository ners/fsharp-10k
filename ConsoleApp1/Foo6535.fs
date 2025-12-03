namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6535 = Foo of Foo6534 | Bar

[<RequireQualifiedAccess>]
module Foo6535 =
    let foo: Foo6535 = Foo6535.Foo Foo6534.foo
