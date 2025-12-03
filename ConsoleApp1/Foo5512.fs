namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5512 = Foo of Foo5511 | Bar

[<RequireQualifiedAccess>]
module Foo5512 =
    let foo: Foo5512 = Foo5512.Foo Foo5511.foo
