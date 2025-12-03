namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7187 = Foo of Foo7186 | Bar

[<RequireQualifiedAccess>]
module Foo7187 =
    let foo: Foo7187 = Foo7187.Foo Foo7186.foo
