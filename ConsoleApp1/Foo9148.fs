namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9148 = Foo of Foo9147 | Bar

[<RequireQualifiedAccess>]
module Foo9148 =
    let foo: Foo9148 = Foo9148.Foo Foo9147.foo
