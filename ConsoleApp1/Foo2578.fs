namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2578 = Foo of Foo2577 | Bar

[<RequireQualifiedAccess>]
module Foo2578 =
    let foo: Foo2578 = Foo2578.Foo Foo2577.foo
