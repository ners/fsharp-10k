namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo359 = Foo of Foo358 | Bar

[<RequireQualifiedAccess>]
module Foo359 =
    let foo: Foo359 = Foo359.Foo Foo358.foo
