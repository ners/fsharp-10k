namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7053 = Foo of Foo7052 | Bar

[<RequireQualifiedAccess>]
module Foo7053 =
    let foo: Foo7053 = Foo7053.Foo Foo7052.foo
