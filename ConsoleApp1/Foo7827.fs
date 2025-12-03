namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7827 = Foo of Foo7826 | Bar

[<RequireQualifiedAccess>]
module Foo7827 =
    let foo: Foo7827 = Foo7827.Foo Foo7826.foo
