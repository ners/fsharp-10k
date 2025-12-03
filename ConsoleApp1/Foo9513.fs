namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9513 = Foo of Foo9512 | Bar

[<RequireQualifiedAccess>]
module Foo9513 =
    let foo: Foo9513 = Foo9513.Foo Foo9512.foo
