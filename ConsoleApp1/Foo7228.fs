namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7228 = Foo of Foo7227 | Bar

[<RequireQualifiedAccess>]
module Foo7228 =
    let foo: Foo7228 = Foo7228.Foo Foo7227.foo
