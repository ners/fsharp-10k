namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9068 = Foo of Foo9067 | Bar

[<RequireQualifiedAccess>]
module Foo9068 =
    let foo: Foo9068 = Foo9068.Foo Foo9067.foo
