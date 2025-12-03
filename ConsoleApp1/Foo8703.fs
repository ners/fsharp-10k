namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8703 = Foo of Foo8702 | Bar

[<RequireQualifiedAccess>]
module Foo8703 =
    let foo: Foo8703 = Foo8703.Foo Foo8702.foo
