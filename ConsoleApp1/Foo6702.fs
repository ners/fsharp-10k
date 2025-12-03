namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6702 = Foo of Foo6701 | Bar

[<RequireQualifiedAccess>]
module Foo6702 =
    let foo: Foo6702 = Foo6702.Foo Foo6701.foo
