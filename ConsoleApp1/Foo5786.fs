namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5786 = Foo of Foo5785 | Bar

[<RequireQualifiedAccess>]
module Foo5786 =
    let foo: Foo5786 = Foo5786.Foo Foo5785.foo
