namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6402 = Foo of Foo6401 | Bar

[<RequireQualifiedAccess>]
module Foo6402 =
    let foo: Foo6402 = Foo6402.Foo Foo6401.foo
