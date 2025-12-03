namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6646 = Foo of Foo6645 | Bar

[<RequireQualifiedAccess>]
module Foo6646 =
    let foo: Foo6646 = Foo6646.Foo Foo6645.foo
