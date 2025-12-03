namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7848 = Foo of Foo7847 | Bar

[<RequireQualifiedAccess>]
module Foo7848 =
    let foo: Foo7848 = Foo7848.Foo Foo7847.foo
