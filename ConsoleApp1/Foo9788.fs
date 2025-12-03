namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9788 = Foo of Foo9787 | Bar

[<RequireQualifiedAccess>]
module Foo9788 =
    let foo: Foo9788 = Foo9788.Foo Foo9787.foo
