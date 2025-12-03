namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2609 = Foo of Foo2608 | Bar

[<RequireQualifiedAccess>]
module Foo2609 =
    let foo: Foo2609 = Foo2609.Foo Foo2608.foo
