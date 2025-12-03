namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2741 = Foo of Foo2740 | Bar

[<RequireQualifiedAccess>]
module Foo2741 =
    let foo: Foo2741 = Foo2741.Foo Foo2740.foo
