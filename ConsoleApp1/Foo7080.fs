namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7080 = Foo of Foo7079 | Bar

[<RequireQualifiedAccess>]
module Foo7080 =
    let foo: Foo7080 = Foo7080.Foo Foo7079.foo
