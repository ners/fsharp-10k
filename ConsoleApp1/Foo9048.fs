namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9048 = Foo of Foo9047 | Bar

[<RequireQualifiedAccess>]
module Foo9048 =
    let foo: Foo9048 = Foo9048.Foo Foo9047.foo
