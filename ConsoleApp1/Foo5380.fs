namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5380 = Foo of Foo5379 | Bar

[<RequireQualifiedAccess>]
module Foo5380 =
    let foo: Foo5380 = Foo5380.Foo Foo5379.foo
