namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2703 = Foo of Foo2702 | Bar

[<RequireQualifiedAccess>]
module Foo2703 =
    let foo: Foo2703 = Foo2703.Foo Foo2702.foo
