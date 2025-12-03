namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6243 = Foo of Foo6242 | Bar

[<RequireQualifiedAccess>]
module Foo6243 =
    let foo: Foo6243 = Foo6243.Foo Foo6242.foo
