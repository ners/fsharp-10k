namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5031 = Foo of Foo5030 | Bar

[<RequireQualifiedAccess>]
module Foo5031 =
    let foo: Foo5031 = Foo5031.Foo Foo5030.foo
