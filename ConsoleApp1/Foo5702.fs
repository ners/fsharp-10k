namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5702 = Foo of Foo5701 | Bar

[<RequireQualifiedAccess>]
module Foo5702 =
    let foo: Foo5702 = Foo5702.Foo Foo5701.foo
