namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9714 = Foo of Foo9713 | Bar

[<RequireQualifiedAccess>]
module Foo9714 =
    let foo: Foo9714 = Foo9714.Foo Foo9713.foo
