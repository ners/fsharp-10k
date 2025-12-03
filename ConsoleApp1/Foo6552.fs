namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6552 = Foo of Foo6551 | Bar

[<RequireQualifiedAccess>]
module Foo6552 =
    let foo: Foo6552 = Foo6552.Foo Foo6551.foo
