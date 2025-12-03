namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7849 = Foo of Foo7848 | Bar

[<RequireQualifiedAccess>]
module Foo7849 =
    let foo: Foo7849 = Foo7849.Foo Foo7848.foo
