namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5658 = Foo of Foo5657 | Bar

[<RequireQualifiedAccess>]
module Foo5658 =
    let foo: Foo5658 = Foo5658.Foo Foo5657.foo
