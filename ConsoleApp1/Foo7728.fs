namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7728 = Foo of Foo7727 | Bar

[<RequireQualifiedAccess>]
module Foo7728 =
    let foo: Foo7728 = Foo7728.Foo Foo7727.foo
