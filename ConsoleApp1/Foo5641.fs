namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5641 = Foo of Foo5640 | Bar

[<RequireQualifiedAccess>]
module Foo5641 =
    let foo: Foo5641 = Foo5641.Foo Foo5640.foo
