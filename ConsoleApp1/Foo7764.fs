namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7764 = Foo of Foo7763 | Bar

[<RequireQualifiedAccess>]
module Foo7764 =
    let foo: Foo7764 = Foo7764.Foo Foo7763.foo
