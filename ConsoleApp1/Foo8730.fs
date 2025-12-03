namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8730 = Foo of Foo8729 | Bar

[<RequireQualifiedAccess>]
module Foo8730 =
    let foo: Foo8730 = Foo8730.Foo Foo8729.foo
