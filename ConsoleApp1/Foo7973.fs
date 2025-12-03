namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7973 = Foo of Foo7972 | Bar

[<RequireQualifiedAccess>]
module Foo7973 =
    let foo: Foo7973 = Foo7973.Foo Foo7972.foo
