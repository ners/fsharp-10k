namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5682 = Foo of Foo5681 | Bar

[<RequireQualifiedAccess>]
module Foo5682 =
    let foo: Foo5682 = Foo5682.Foo Foo5681.foo
