namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2845 = Foo of Foo2844 | Bar

[<RequireQualifiedAccess>]
module Foo2845 =
    let foo: Foo2845 = Foo2845.Foo Foo2844.foo
