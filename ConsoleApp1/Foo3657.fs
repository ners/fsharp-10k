namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3657 = Foo of Foo3656 | Bar

[<RequireQualifiedAccess>]
module Foo3657 =
    let foo: Foo3657 = Foo3657.Foo Foo3656.foo
