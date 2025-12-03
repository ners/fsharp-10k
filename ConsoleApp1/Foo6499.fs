namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6499 = Foo of Foo6498 | Bar

[<RequireQualifiedAccess>]
module Foo6499 =
    let foo: Foo6499 = Foo6499.Foo Foo6498.foo
