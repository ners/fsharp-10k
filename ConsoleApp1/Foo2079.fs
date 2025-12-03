namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2079 = Foo of Foo2078 | Bar

[<RequireQualifiedAccess>]
module Foo2079 =
    let foo: Foo2079 = Foo2079.Foo Foo2078.foo
