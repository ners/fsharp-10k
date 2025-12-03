namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3605 = Foo of Foo3604 | Bar

[<RequireQualifiedAccess>]
module Foo3605 =
    let foo: Foo3605 = Foo3605.Foo Foo3604.foo
