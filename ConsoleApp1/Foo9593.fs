namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9593 = Foo of Foo9592 | Bar

[<RequireQualifiedAccess>]
module Foo9593 =
    let foo: Foo9593 = Foo9593.Foo Foo9592.foo
