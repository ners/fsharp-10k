namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6035 = Foo of Foo6034 | Bar

[<RequireQualifiedAccess>]
module Foo6035 =
    let foo: Foo6035 = Foo6035.Foo Foo6034.foo
