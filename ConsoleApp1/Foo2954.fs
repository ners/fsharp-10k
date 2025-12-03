namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2954 = Foo of Foo2953 | Bar

[<RequireQualifiedAccess>]
module Foo2954 =
    let foo: Foo2954 = Foo2954.Foo Foo2953.foo
