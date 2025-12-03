namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3460 = Foo of Foo3459 | Bar

[<RequireQualifiedAccess>]
module Foo3460 =
    let foo: Foo3460 = Foo3460.Foo Foo3459.foo
