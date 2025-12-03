namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8658 = Foo of Foo8657 | Bar

[<RequireQualifiedAccess>]
module Foo8658 =
    let foo: Foo8658 = Foo8658.Foo Foo8657.foo
