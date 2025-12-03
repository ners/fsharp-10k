namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo275 = Foo of Foo274 | Bar

[<RequireQualifiedAccess>]
module Foo275 =
    let foo: Foo275 = Foo275.Foo Foo274.foo
