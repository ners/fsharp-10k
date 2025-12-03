namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7076 = Foo of Foo7075 | Bar

[<RequireQualifiedAccess>]
module Foo7076 =
    let foo: Foo7076 = Foo7076.Foo Foo7075.foo
