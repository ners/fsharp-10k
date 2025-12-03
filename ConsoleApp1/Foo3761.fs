namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3761 = Foo of Foo3760 | Bar

[<RequireQualifiedAccess>]
module Foo3761 =
    let foo: Foo3761 = Foo3761.Foo Foo3760.foo
