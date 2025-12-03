namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6703 = Foo of Foo6702 | Bar

[<RequireQualifiedAccess>]
module Foo6703 =
    let foo: Foo6703 = Foo6703.Foo Foo6702.foo
