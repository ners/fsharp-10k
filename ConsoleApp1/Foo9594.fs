namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9594 = Foo of Foo9593 | Bar

[<RequireQualifiedAccess>]
module Foo9594 =
    let foo: Foo9594 = Foo9594.Foo Foo9593.foo
