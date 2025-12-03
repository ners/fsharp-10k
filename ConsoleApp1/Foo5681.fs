namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5681 = Foo of Foo5680 | Bar

[<RequireQualifiedAccess>]
module Foo5681 =
    let foo: Foo5681 = Foo5681.Foo Foo5680.foo
