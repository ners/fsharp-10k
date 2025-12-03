namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5763 = Foo of Foo5762 | Bar

[<RequireQualifiedAccess>]
module Foo5763 =
    let foo: Foo5763 = Foo5763.Foo Foo5762.foo
