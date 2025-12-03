namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2676 = Foo of Foo2675 | Bar

[<RequireQualifiedAccess>]
module Foo2676 =
    let foo: Foo2676 = Foo2676.Foo Foo2675.foo
