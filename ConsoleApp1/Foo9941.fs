namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9941 = Foo of Foo9940 | Bar

[<RequireQualifiedAccess>]
module Foo9941 =
    let foo: Foo9941 = Foo9941.Foo Foo9940.foo
