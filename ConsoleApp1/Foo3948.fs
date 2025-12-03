namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3948 = Foo of Foo3947 | Bar

[<RequireQualifiedAccess>]
module Foo3948 =
    let foo: Foo3948 = Foo3948.Foo Foo3947.foo
