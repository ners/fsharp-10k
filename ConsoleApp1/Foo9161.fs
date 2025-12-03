namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9161 = Foo of Foo9160 | Bar

[<RequireQualifiedAccess>]
module Foo9161 =
    let foo: Foo9161 = Foo9161.Foo Foo9160.foo
