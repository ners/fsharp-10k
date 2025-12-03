namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3744 = Foo of Foo3743 | Bar

[<RequireQualifiedAccess>]
module Foo3744 =
    let foo: Foo3744 = Foo3744.Foo Foo3743.foo
