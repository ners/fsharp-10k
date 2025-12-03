namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7507 = Foo of Foo7506 | Bar

[<RequireQualifiedAccess>]
module Foo7507 =
    let foo: Foo7507 = Foo7507.Foo Foo7506.foo
