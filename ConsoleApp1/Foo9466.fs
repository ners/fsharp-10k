namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9466 = Foo of Foo9465 | Bar

[<RequireQualifiedAccess>]
module Foo9466 =
    let foo: Foo9466 = Foo9466.Foo Foo9465.foo
