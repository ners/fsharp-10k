namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9869 = Foo of Foo9868 | Bar

[<RequireQualifiedAccess>]
module Foo9869 =
    let foo: Foo9869 = Foo9869.Foo Foo9868.foo
