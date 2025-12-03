namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7834 = Foo of Foo7833 | Bar

[<RequireQualifiedAccess>]
module Foo7834 =
    let foo: Foo7834 = Foo7834.Foo Foo7833.foo
