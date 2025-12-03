namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5770 = Foo of Foo5769 | Bar

[<RequireQualifiedAccess>]
module Foo5770 =
    let foo: Foo5770 = Foo5770.Foo Foo5769.foo
