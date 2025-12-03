namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7950 = Foo of Foo7949 | Bar

[<RequireQualifiedAccess>]
module Foo7950 =
    let foo: Foo7950 = Foo7950.Foo Foo7949.foo
