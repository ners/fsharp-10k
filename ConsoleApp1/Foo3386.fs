namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3386 = Foo of Foo3385 | Bar

[<RequireQualifiedAccess>]
module Foo3386 =
    let foo: Foo3386 = Foo3386.Foo Foo3385.foo
