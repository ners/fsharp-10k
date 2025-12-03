namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2428 = Foo of Foo2427 | Bar

[<RequireQualifiedAccess>]
module Foo2428 =
    let foo: Foo2428 = Foo2428.Foo Foo2427.foo
