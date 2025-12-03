namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2702 = Foo of Foo2701 | Bar

[<RequireQualifiedAccess>]
module Foo2702 =
    let foo: Foo2702 = Foo2702.Foo Foo2701.foo
