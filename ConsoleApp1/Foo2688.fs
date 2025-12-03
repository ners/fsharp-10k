namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2688 = Foo of Foo2687 | Bar

[<RequireQualifiedAccess>]
module Foo2688 =
    let foo: Foo2688 = Foo2688.Foo Foo2687.foo
