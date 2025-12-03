namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3643 = Foo of Foo3642 | Bar

[<RequireQualifiedAccess>]
module Foo3643 =
    let foo: Foo3643 = Foo3643.Foo Foo3642.foo
