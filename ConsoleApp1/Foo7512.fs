namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7512 = Foo of Foo7511 | Bar

[<RequireQualifiedAccess>]
module Foo7512 =
    let foo: Foo7512 = Foo7512.Foo Foo7511.foo
