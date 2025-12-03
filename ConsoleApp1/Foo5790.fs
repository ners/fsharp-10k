namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5790 = Foo of Foo5789 | Bar

[<RequireQualifiedAccess>]
module Foo5790 =
    let foo: Foo5790 = Foo5790.Foo Foo5789.foo
