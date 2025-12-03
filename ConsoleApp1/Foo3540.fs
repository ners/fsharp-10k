namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3540 = Foo of Foo3539 | Bar

[<RequireQualifiedAccess>]
module Foo3540 =
    let foo: Foo3540 = Foo3540.Foo Foo3539.foo
