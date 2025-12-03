namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5114 = Foo of Foo5113 | Bar

[<RequireQualifiedAccess>]
module Foo5114 =
    let foo: Foo5114 = Foo5114.Foo Foo5113.foo
