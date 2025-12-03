namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5964 = Foo of Foo5963 | Bar

[<RequireQualifiedAccess>]
module Foo5964 =
    let foo: Foo5964 = Foo5964.Foo Foo5963.foo
