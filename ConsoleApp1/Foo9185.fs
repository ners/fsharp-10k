namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9185 = Foo of Foo9184 | Bar

[<RequireQualifiedAccess>]
module Foo9185 =
    let foo: Foo9185 = Foo9185.Foo Foo9184.foo
