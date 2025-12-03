namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9249 = Foo of Foo9248 | Bar

[<RequireQualifiedAccess>]
module Foo9249 =
    let foo: Foo9249 = Foo9249.Foo Foo9248.foo
