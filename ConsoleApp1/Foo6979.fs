namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6979 = Foo of Foo6978 | Bar

[<RequireQualifiedAccess>]
module Foo6979 =
    let foo: Foo6979 = Foo6979.Foo Foo6978.foo
