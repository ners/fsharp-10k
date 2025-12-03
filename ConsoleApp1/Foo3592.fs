namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3592 = Foo of Foo3591 | Bar

[<RequireQualifiedAccess>]
module Foo3592 =
    let foo: Foo3592 = Foo3592.Foo Foo3591.foo
