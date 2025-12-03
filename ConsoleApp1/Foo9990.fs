namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9990 = Foo of Foo9989 | Bar

[<RequireQualifiedAccess>]
module Foo9990 =
    let foo: Foo9990 = Foo9990.Foo Foo9989.foo
