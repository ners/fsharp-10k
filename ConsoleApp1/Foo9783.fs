namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9783 = Foo of Foo9782 | Bar

[<RequireQualifiedAccess>]
module Foo9783 =
    let foo: Foo9783 = Foo9783.Foo Foo9782.foo
