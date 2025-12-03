namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9703 = Foo of Foo9702 | Bar

[<RequireQualifiedAccess>]
module Foo9703 =
    let foo: Foo9703 = Foo9703.Foo Foo9702.foo
