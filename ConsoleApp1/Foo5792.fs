namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5792 = Foo of Foo5791 | Bar

[<RequireQualifiedAccess>]
module Foo5792 =
    let foo: Foo5792 = Foo5792.Foo Foo5791.foo
