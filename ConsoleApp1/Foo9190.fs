namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9190 = Foo of Foo9189 | Bar

[<RequireQualifiedAccess>]
module Foo9190 =
    let foo: Foo9190 = Foo9190.Foo Foo9189.foo
