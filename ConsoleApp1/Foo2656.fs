namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2656 = Foo of Foo2655 | Bar

[<RequireQualifiedAccess>]
module Foo2656 =
    let foo: Foo2656 = Foo2656.Foo Foo2655.foo
