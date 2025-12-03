namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2844 = Foo of Foo2843 | Bar

[<RequireQualifiedAccess>]
module Foo2844 =
    let foo: Foo2844 = Foo2844.Foo Foo2843.foo
