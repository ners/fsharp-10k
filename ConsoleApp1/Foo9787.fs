namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9787 = Foo of Foo9786 | Bar

[<RequireQualifiedAccess>]
module Foo9787 =
    let foo: Foo9787 = Foo9787.Foo Foo9786.foo
