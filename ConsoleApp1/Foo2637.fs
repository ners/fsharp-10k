namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2637 = Foo of Foo2636 | Bar

[<RequireQualifiedAccess>]
module Foo2637 =
    let foo: Foo2637 = Foo2637.Foo Foo2636.foo
