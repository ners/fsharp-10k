namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo747 = Foo of Foo746 | Bar

[<RequireQualifiedAccess>]
module Foo747 =
    let foo: Foo747 = Foo747.Foo Foo746.foo
