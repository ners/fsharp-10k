namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo691 = Foo of Foo690 | Bar

[<RequireQualifiedAccess>]
module Foo691 =
    let foo: Foo691 = Foo691.Foo Foo690.foo
