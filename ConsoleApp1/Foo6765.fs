namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6765 = Foo of Foo6764 | Bar

[<RequireQualifiedAccess>]
module Foo6765 =
    let foo: Foo6765 = Foo6765.Foo Foo6764.foo
