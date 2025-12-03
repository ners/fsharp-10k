namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7729 = Foo of Foo7728 | Bar

[<RequireQualifiedAccess>]
module Foo7729 =
    let foo: Foo7729 = Foo7729.Foo Foo7728.foo
