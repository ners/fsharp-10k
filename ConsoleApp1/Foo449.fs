namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo449 = Foo of Foo448 | Bar

[<RequireQualifiedAccess>]
module Foo449 =
    let foo: Foo449 = Foo449.Foo Foo448.foo
