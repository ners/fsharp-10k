namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3644 = Foo of Foo3643 | Bar

[<RequireQualifiedAccess>]
module Foo3644 =
    let foo: Foo3644 = Foo3644.Foo Foo3643.foo
