namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5549 = Foo of Foo5548 | Bar

[<RequireQualifiedAccess>]
module Foo5549 =
    let foo: Foo5549 = Foo5549.Foo Foo5548.foo
