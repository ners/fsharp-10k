namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo261 = Foo of Foo260 | Bar

[<RequireQualifiedAccess>]
module Foo261 =
    let foo: Foo261 = Foo261.Foo Foo260.foo
