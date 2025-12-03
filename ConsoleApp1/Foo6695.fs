namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6695 = Foo of Foo6694 | Bar

[<RequireQualifiedAccess>]
module Foo6695 =
    let foo: Foo6695 = Foo6695.Foo Foo6694.foo
