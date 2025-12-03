namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8798 = Foo of Foo8797 | Bar

[<RequireQualifiedAccess>]
module Foo8798 =
    let foo: Foo8798 = Foo8798.Foo Foo8797.foo
