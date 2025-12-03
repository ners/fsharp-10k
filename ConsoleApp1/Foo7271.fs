namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7271 = Foo of Foo7270 | Bar

[<RequireQualifiedAccess>]
module Foo7271 =
    let foo: Foo7271 = Foo7271.Foo Foo7270.foo
