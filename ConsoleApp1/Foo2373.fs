namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2373 = Foo of Foo2372 | Bar

[<RequireQualifiedAccess>]
module Foo2373 =
    let foo: Foo2373 = Foo2373.Foo Foo2372.foo
