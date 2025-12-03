namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9638 = Foo of Foo9637 | Bar

[<RequireQualifiedAccess>]
module Foo9638 =
    let foo: Foo9638 = Foo9638.Foo Foo9637.foo
