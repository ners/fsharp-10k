namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3784 = Foo of Foo3783 | Bar

[<RequireQualifiedAccess>]
module Foo3784 =
    let foo: Foo3784 = Foo3784.Foo Foo3783.foo
