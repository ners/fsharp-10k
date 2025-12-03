namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3702 = Foo of Foo3701 | Bar

[<RequireQualifiedAccess>]
module Foo3702 =
    let foo: Foo3702 = Foo3702.Foo Foo3701.foo
