namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7087 = Foo of Foo7086 | Bar

[<RequireQualifiedAccess>]
module Foo7087 =
    let foo: Foo7087 = Foo7087.Foo Foo7086.foo
