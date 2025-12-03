namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3385 = Foo of Foo3384 | Bar

[<RequireQualifiedAccess>]
module Foo3385 =
    let foo: Foo3385 = Foo3385.Foo Foo3384.foo
