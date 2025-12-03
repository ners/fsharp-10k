namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo276 = Foo of Foo275 | Bar

[<RequireQualifiedAccess>]
module Foo276 =
    let foo: Foo276 = Foo276.Foo Foo275.foo
