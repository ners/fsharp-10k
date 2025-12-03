namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5093 = Foo of Foo5092 | Bar

[<RequireQualifiedAccess>]
module Foo5093 =
    let foo: Foo5093 = Foo5093.Foo Foo5092.foo
