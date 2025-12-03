namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3926 = Foo of Foo3925 | Bar

[<RequireQualifiedAccess>]
module Foo3926 =
    let foo: Foo3926 = Foo3926.Foo Foo3925.foo
