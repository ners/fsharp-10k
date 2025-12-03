namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9702 = Foo of Foo9701 | Bar

[<RequireQualifiedAccess>]
module Foo9702 =
    let foo: Foo9702 = Foo9702.Foo Foo9701.foo
