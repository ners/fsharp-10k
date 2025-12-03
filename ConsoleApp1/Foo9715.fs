namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9715 = Foo of Foo9714 | Bar

[<RequireQualifiedAccess>]
module Foo9715 =
    let foo: Foo9715 = Foo9715.Foo Foo9714.foo
