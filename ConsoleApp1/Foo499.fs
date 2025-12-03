namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo499 = Foo of Foo498 | Bar

[<RequireQualifiedAccess>]
module Foo499 =
    let foo: Foo499 = Foo499.Foo Foo498.foo
