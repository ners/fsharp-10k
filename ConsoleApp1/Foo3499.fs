namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3499 = Foo of Foo3498 | Bar

[<RequireQualifiedAccess>]
module Foo3499 =
    let foo: Foo3499 = Foo3499.Foo Foo3498.foo
