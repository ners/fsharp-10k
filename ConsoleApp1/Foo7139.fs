namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7139 = Foo of Foo7138 | Bar

[<RequireQualifiedAccess>]
module Foo7139 =
    let foo: Foo7139 = Foo7139.Foo Foo7138.foo
