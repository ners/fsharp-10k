namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2588 = Foo of Foo2587 | Bar

[<RequireQualifiedAccess>]
module Foo2588 =
    let foo: Foo2588 = Foo2588.Foo Foo2587.foo
