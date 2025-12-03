namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9465 = Foo of Foo9464 | Bar

[<RequireQualifiedAccess>]
module Foo9465 =
    let foo: Foo9465 = Foo9465.Foo Foo9464.foo
