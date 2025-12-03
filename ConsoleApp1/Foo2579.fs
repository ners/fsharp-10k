namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2579 = Foo of Foo2578 | Bar

[<RequireQualifiedAccess>]
module Foo2579 =
    let foo: Foo2579 = Foo2579.Foo Foo2578.foo
