namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2689 = Foo of Foo2688 | Bar

[<RequireQualifiedAccess>]
module Foo2689 =
    let foo: Foo2689 = Foo2689.Foo Foo2688.foo
