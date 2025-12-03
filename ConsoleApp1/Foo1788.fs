namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1788 = Foo of Foo1787 | Bar

[<RequireQualifiedAccess>]
module Foo1788 =
    let foo: Foo1788 = Foo1788.Foo Foo1787.foo
