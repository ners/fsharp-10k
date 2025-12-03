namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7258 = Foo of Foo7257 | Bar

[<RequireQualifiedAccess>]
module Foo7258 =
    let foo: Foo7258 = Foo7258.Foo Foo7257.foo
