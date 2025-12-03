namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9037 = Foo of Foo9036 | Bar

[<RequireQualifiedAccess>]
module Foo9037 =
    let foo: Foo9037 = Foo9037.Foo Foo9036.foo
