namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7796 = Foo of Foo7795 | Bar

[<RequireQualifiedAccess>]
module Foo7796 =
    let foo: Foo7796 = Foo7796.Foo Foo7795.foo
