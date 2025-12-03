namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5816 = Foo of Foo5815 | Bar

[<RequireQualifiedAccess>]
module Foo5816 =
    let foo: Foo5816 = Foo5816.Foo Foo5815.foo
