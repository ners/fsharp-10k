namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9069 = Foo of Foo9068 | Bar

[<RequireQualifiedAccess>]
module Foo9069 =
    let foo: Foo9069 = Foo9069.Foo Foo9068.foo
