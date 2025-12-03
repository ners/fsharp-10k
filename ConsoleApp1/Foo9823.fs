namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9823 = Foo of Foo9822 | Bar

[<RequireQualifiedAccess>]
module Foo9823 =
    let foo: Foo9823 = Foo9823.Foo Foo9822.foo
