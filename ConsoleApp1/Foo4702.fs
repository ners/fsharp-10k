namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4702 = Foo of Foo4701 | Bar

[<RequireQualifiedAccess>]
module Foo4702 =
    let foo: Foo4702 = Foo4702.Foo Foo4701.foo
