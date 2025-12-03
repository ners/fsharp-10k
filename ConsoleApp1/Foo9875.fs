namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9875 = Foo of Foo9874 | Bar

[<RequireQualifiedAccess>]
module Foo9875 =
    let foo: Foo9875 = Foo9875.Foo Foo9874.foo
