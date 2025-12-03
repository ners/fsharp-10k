namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7056 = Foo of Foo7055 | Bar

[<RequireQualifiedAccess>]
module Foo7056 =
    let foo: Foo7056 = Foo7056.Foo Foo7055.foo
