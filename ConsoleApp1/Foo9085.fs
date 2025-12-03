namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9085 = Foo of Foo9084 | Bar

[<RequireQualifiedAccess>]
module Foo9085 =
    let foo: Foo9085 = Foo9085.Foo Foo9084.foo
