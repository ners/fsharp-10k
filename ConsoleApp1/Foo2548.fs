namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2548 = Foo of Foo2547 | Bar

[<RequireQualifiedAccess>]
module Foo2548 =
    let foo: Foo2548 = Foo2548.Foo Foo2547.foo
