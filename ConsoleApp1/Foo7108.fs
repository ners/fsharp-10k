namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7108 = Foo of Foo7107 | Bar

[<RequireQualifiedAccess>]
module Foo7108 =
    let foo: Foo7108 = Foo7108.Foo Foo7107.foo
