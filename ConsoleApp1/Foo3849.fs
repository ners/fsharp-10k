namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3849 = Foo of Foo3848 | Bar

[<RequireQualifiedAccess>]
module Foo3849 =
    let foo: Foo3849 = Foo3849.Foo Foo3848.foo
