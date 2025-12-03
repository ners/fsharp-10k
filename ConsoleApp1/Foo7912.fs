namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7912 = Foo of Foo7911 | Bar

[<RequireQualifiedAccess>]
module Foo7912 =
    let foo: Foo7912 = Foo7912.Foo Foo7911.foo
