namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5332 = Foo of Foo5331 | Bar

[<RequireQualifiedAccess>]
module Foo5332 =
    let foo: Foo5332 = Foo5332.Foo Foo5331.foo
