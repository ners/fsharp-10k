namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5729 = Foo of Foo5728 | Bar

[<RequireQualifiedAccess>]
module Foo5729 =
    let foo: Foo5729 = Foo5729.Foo Foo5728.foo
