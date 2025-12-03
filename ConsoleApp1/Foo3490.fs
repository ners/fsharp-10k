namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3490 = Foo of Foo3489 | Bar

[<RequireQualifiedAccess>]
module Foo3490 =
    let foo: Foo3490 = Foo3490.Foo Foo3489.foo
