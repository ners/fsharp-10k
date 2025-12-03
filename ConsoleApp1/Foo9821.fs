namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9821 = Foo of Foo9820 | Bar

[<RequireQualifiedAccess>]
module Foo9821 =
    let foo: Foo9821 = Foo9821.Foo Foo9820.foo
