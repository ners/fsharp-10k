namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6482 = Foo of Foo6481 | Bar

[<RequireQualifiedAccess>]
module Foo6482 =
    let foo: Foo6482 = Foo6482.Foo Foo6481.foo
