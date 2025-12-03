namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6788 = Foo of Foo6787 | Bar

[<RequireQualifiedAccess>]
module Foo6788 =
    let foo: Foo6788 = Foo6788.Foo Foo6787.foo
