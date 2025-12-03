namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9874 = Foo of Foo9873 | Bar

[<RequireQualifiedAccess>]
module Foo9874 =
    let foo: Foo9874 = Foo9874.Foo Foo9873.foo
