namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9945 = Foo of Foo9944 | Bar

[<RequireQualifiedAccess>]
module Foo9945 =
    let foo: Foo9945 = Foo9945.Foo Foo9944.foo
