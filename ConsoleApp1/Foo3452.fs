namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3452 = Foo of Foo3451 | Bar

[<RequireQualifiedAccess>]
module Foo3452 =
    let foo: Foo3452 = Foo3452.Foo Foo3451.foo
