namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7765 = Foo of Foo7764 | Bar

[<RequireQualifiedAccess>]
module Foo7765 =
    let foo: Foo7765 = Foo7765.Foo Foo7764.foo
