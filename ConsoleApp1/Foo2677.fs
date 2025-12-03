namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2677 = Foo of Foo2676 | Bar

[<RequireQualifiedAccess>]
module Foo2677 =
    let foo: Foo2677 = Foo2677.Foo Foo2676.foo
