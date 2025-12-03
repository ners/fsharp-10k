namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9942 = Foo of Foo9941 | Bar

[<RequireQualifiedAccess>]
module Foo9942 =
    let foo: Foo9942 = Foo9942.Foo Foo9941.foo
