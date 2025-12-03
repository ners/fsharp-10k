namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6980 = Foo of Foo6979 | Bar

[<RequireQualifiedAccess>]
module Foo6980 =
    let foo: Foo6980 = Foo6980.Foo Foo6979.foo
