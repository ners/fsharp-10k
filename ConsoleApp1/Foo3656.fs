namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3656 = Foo of Foo3655 | Bar

[<RequireQualifiedAccess>]
module Foo3656 =
    let foo: Foo3656 = Foo3656.Foo Foo3655.foo
