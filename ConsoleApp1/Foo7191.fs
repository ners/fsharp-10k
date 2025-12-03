namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7191 = Foo of Foo7190 | Bar

[<RequireQualifiedAccess>]
module Foo7191 =
    let foo: Foo7191 = Foo7191.Foo Foo7190.foo
