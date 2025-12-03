namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7962 = Foo of Foo7961 | Bar

[<RequireQualifiedAccess>]
module Foo7962 =
    let foo: Foo7962 = Foo7962.Foo Foo7961.foo
