namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3297 = Foo of Foo3296 | Bar

[<RequireQualifiedAccess>]
module Foo3297 =
    let foo: Foo3297 = Foo3297.Foo Foo3296.foo
