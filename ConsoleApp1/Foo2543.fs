namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2543 = Foo of Foo2542 | Bar

[<RequireQualifiedAccess>]
module Foo2543 =
    let foo: Foo2543 = Foo2543.Foo Foo2542.foo
