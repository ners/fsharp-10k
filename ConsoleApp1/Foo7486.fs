namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7486 = Foo of Foo7485 | Bar

[<RequireQualifiedAccess>]
module Foo7486 =
    let foo: Foo7486 = Foo7486.Foo Foo7485.foo
