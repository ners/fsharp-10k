namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9932 = Foo of Foo9931 | Bar

[<RequireQualifiedAccess>]
module Foo9932 =
    let foo: Foo9932 = Foo9932.Foo Foo9931.foo
