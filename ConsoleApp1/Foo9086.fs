namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9086 = Foo of Foo9085 | Bar

[<RequireQualifiedAccess>]
module Foo9086 =
    let foo: Foo9086 = Foo9086.Foo Foo9085.foo
