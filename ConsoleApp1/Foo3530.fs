namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3530 = Foo of Foo3529 | Bar

[<RequireQualifiedAccess>]
module Foo3530 =
    let foo: Foo3530 = Foo3530.Foo Foo3529.foo
