namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo755 = Foo of Foo754 | Bar

[<RequireQualifiedAccess>]
module Foo755 =
    let foo: Foo755 = Foo755.Foo Foo754.foo
