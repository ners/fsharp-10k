namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3633 = Foo of Foo3632 | Bar

[<RequireQualifiedAccess>]
module Foo3633 =
    let foo: Foo3633 = Foo3633.Foo Foo3632.foo
