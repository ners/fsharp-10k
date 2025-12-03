namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8363 = Foo of Foo8362 | Bar

[<RequireQualifiedAccess>]
module Foo8363 =
    let foo: Foo8363 = Foo8363.Foo Foo8362.foo
