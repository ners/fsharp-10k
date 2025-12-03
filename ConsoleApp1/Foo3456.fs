namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3456 = Foo of Foo3455 | Bar

[<RequireQualifiedAccess>]
module Foo3456 =
    let foo: Foo3456 = Foo3456.Foo Foo3455.foo
