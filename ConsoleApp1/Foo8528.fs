namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8528 = Foo of Foo8527 | Bar

[<RequireQualifiedAccess>]
module Foo8528 =
    let foo: Foo8528 = Foo8528.Foo Foo8527.foo
