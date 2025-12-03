namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7027 = Foo of Foo7026 | Bar

[<RequireQualifiedAccess>]
module Foo7027 =
    let foo: Foo7027 = Foo7027.Foo Foo7026.foo
