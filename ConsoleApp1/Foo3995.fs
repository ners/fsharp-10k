namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3995 = Foo of Foo3994 | Bar

[<RequireQualifiedAccess>]
module Foo3995 =
    let foo: Foo3995 = Foo3995.Foo Foo3994.foo
