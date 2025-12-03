namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9926 = Foo of Foo9925 | Bar

[<RequireQualifiedAccess>]
module Foo9926 =
    let foo: Foo9926 = Foo9926.Foo Foo9925.foo
