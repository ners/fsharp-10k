namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6645 = Foo of Foo6644 | Bar

[<RequireQualifiedAccess>]
module Foo6645 =
    let foo: Foo6645 = Foo6645.Foo Foo6644.foo
