namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2078 = Foo of Foo2077 | Bar

[<RequireQualifiedAccess>]
module Foo2078 =
    let foo: Foo2078 = Foo2078.Foo Foo2077.foo
