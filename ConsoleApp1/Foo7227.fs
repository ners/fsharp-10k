namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7227 = Foo of Foo7226 | Bar

[<RequireQualifiedAccess>]
module Foo7227 =
    let foo: Foo7227 = Foo7227.Foo Foo7226.foo
