namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo635 = Foo of Foo634 | Bar

[<RequireQualifiedAccess>]
module Foo635 =
    let foo: Foo635 = Foo635.Foo Foo634.foo
