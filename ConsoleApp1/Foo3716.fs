namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3716 = Foo of Foo3715 | Bar

[<RequireQualifiedAccess>]
module Foo3716 =
    let foo: Foo3716 = Foo3716.Foo Foo3715.foo
