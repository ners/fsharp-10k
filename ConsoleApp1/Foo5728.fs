namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5728 = Foo of Foo5727 | Bar

[<RequireQualifiedAccess>]
module Foo5728 =
    let foo: Foo5728 = Foo5728.Foo Foo5727.foo
