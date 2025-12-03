namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2965 = Foo of Foo2964 | Bar

[<RequireQualifiedAccess>]
module Foo2965 =
    let foo: Foo2965 = Foo2965.Foo Foo2964.foo
