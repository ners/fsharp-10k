namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3682 = Foo of Foo3681 | Bar

[<RequireQualifiedAccess>]
module Foo3682 =
    let foo: Foo3682 = Foo3682.Foo Foo3681.foo
