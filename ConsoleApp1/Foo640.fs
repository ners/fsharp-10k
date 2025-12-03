namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo640 = Foo of Foo639 | Bar

[<RequireQualifiedAccess>]
module Foo640 =
    let foo: Foo640 = Foo640.Foo Foo639.foo
