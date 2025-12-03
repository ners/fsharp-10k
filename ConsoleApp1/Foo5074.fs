namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5074 = Foo of Foo5073 | Bar

[<RequireQualifiedAccess>]
module Foo5074 =
    let foo: Foo5074 = Foo5074.Foo Foo5073.foo
