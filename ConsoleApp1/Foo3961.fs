namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3961 = Foo of Foo3960 | Bar

[<RequireQualifiedAccess>]
module Foo3961 =
    let foo: Foo3961 = Foo3961.Foo Foo3960.foo
