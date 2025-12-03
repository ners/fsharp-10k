namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3457 = Foo of Foo3456 | Bar

[<RequireQualifiedAccess>]
module Foo3457 =
    let foo: Foo3457 = Foo3457.Foo Foo3456.foo
