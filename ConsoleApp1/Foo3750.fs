namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3750 = Foo of Foo3749 | Bar

[<RequireQualifiedAccess>]
module Foo3750 =
    let foo: Foo3750 = Foo3750.Foo Foo3749.foo
