namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9357 = Foo of Foo9356 | Bar

[<RequireQualifiedAccess>]
module Foo9357 =
    let foo: Foo9357 = Foo9357.Foo Foo9356.foo
