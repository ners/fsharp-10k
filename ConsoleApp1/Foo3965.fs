namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3965 = Foo of Foo3964 | Bar

[<RequireQualifiedAccess>]
module Foo3965 =
    let foo: Foo3965 = Foo3965.Foo Foo3964.foo
