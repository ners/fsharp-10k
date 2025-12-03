namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3141 = Foo of Foo3140 | Bar

[<RequireQualifiedAccess>]
module Foo3141 =
    let foo: Foo3141 = Foo3141.Foo Foo3140.foo
