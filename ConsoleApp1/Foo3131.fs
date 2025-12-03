namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3131 = Foo of Foo3130 | Bar

[<RequireQualifiedAccess>]
module Foo3131 =
    let foo: Foo3131 = Foo3131.Foo Foo3130.foo
