namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7974 = Foo of Foo7973 | Bar

[<RequireQualifiedAccess>]
module Foo7974 =
    let foo: Foo7974 = Foo7974.Foo Foo7973.foo
