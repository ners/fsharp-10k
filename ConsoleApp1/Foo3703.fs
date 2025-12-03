namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3703 = Foo of Foo3702 | Bar

[<RequireQualifiedAccess>]
module Foo3703 =
    let foo: Foo3703 = Foo3703.Foo Foo3702.foo
