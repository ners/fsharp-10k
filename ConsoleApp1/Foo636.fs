namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo636 = Foo of Foo635 | Bar

[<RequireQualifiedAccess>]
module Foo636 =
    let foo: Foo636 = Foo636.Foo Foo635.foo
