namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7855 = Foo of Foo7854 | Bar

[<RequireQualifiedAccess>]
module Foo7855 =
    let foo: Foo7855 = Foo7855.Foo Foo7854.foo
