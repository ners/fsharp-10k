namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9885 = Foo of Foo9884 | Bar

[<RequireQualifiedAccess>]
module Foo9885 =
    let foo: Foo9885 = Foo9885.Foo Foo9884.foo
