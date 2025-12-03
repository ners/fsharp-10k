namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1703 = Foo of Foo1702 | Bar

[<RequireQualifiedAccess>]
module Foo1703 =
    let foo: Foo1703 = Foo1703.Foo Foo1702.foo
