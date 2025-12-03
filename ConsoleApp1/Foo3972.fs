namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3972 = Foo of Foo3971 | Bar

[<RequireQualifiedAccess>]
module Foo3972 =
    let foo: Foo3972 = Foo3972.Foo Foo3971.foo
