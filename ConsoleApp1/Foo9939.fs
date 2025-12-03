namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9939 = Foo of Foo9938 | Bar

[<RequireQualifiedAccess>]
module Foo9939 =
    let foo: Foo9939 = Foo9939.Foo Foo9938.foo
