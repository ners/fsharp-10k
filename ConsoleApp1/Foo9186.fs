namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9186 = Foo of Foo9185 | Bar

[<RequireQualifiedAccess>]
module Foo9186 =
    let foo: Foo9186 = Foo9186.Foo Foo9185.foo
