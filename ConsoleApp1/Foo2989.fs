namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2989 = Foo of Foo2988 | Bar

[<RequireQualifiedAccess>]
module Foo2989 =
    let foo: Foo2989 = Foo2989.Foo Foo2988.foo
