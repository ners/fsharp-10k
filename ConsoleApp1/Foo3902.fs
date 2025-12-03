namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3902 = Foo of Foo3901 | Bar

[<RequireQualifiedAccess>]
module Foo3902 =
    let foo: Foo3902 = Foo3902.Foo Foo3901.foo
