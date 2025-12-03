namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3562 = Foo of Foo3561 | Bar

[<RequireQualifiedAccess>]
module Foo3562 =
    let foo: Foo3562 = Foo3562.Foo Foo3561.foo
