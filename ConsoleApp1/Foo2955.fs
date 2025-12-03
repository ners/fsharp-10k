namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2955 = Foo of Foo2954 | Bar

[<RequireQualifiedAccess>]
module Foo2955 =
    let foo: Foo2955 = Foo2955.Foo Foo2954.foo
