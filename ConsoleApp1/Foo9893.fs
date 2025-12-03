namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9893 = Foo of Foo9892 | Bar

[<RequireQualifiedAccess>]
module Foo9893 =
    let foo: Foo9893 = Foo9893.Foo Foo9892.foo
