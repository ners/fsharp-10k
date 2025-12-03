namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5153 = Foo of Foo5152 | Bar

[<RequireQualifiedAccess>]
module Foo5153 =
    let foo: Foo5153 = Foo5153.Foo Foo5152.foo
