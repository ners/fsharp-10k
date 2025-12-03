namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3296 = Foo of Foo3295 | Bar

[<RequireQualifiedAccess>]
module Foo3296 =
    let foo: Foo3296 = Foo3296.Foo Foo3295.foo
