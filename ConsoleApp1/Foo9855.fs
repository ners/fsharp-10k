namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9855 = Foo of Foo9854 | Bar

[<RequireQualifiedAccess>]
module Foo9855 =
    let foo: Foo9855 = Foo9855.Foo Foo9854.foo
