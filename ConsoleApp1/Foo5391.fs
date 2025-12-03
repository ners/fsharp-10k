namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5391 = Foo of Foo5390 | Bar

[<RequireQualifiedAccess>]
module Foo5391 =
    let foo: Foo5391 = Foo5391.Foo Foo5390.foo
