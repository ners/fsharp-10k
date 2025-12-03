namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo561 = Foo of Foo560 | Bar

[<RequireQualifiedAccess>]
module Foo561 =
    let foo: Foo561 = Foo561.Foo Foo560.foo
