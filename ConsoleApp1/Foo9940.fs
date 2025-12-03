namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9940 = Foo of Foo9939 | Bar

[<RequireQualifiedAccess>]
module Foo9940 =
    let foo: Foo9940 = Foo9940.Foo Foo9939.foo
