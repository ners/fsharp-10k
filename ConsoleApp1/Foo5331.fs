namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5331 = Foo of Foo5330 | Bar

[<RequireQualifiedAccess>]
module Foo5331 =
    let foo: Foo5331 = Foo5331.Foo Foo5330.foo
