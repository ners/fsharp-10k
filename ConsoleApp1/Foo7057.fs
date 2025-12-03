namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7057 = Foo of Foo7056 | Bar

[<RequireQualifiedAccess>]
module Foo7057 =
    let foo: Foo7057 = Foo7057.Foo Foo7056.foo
