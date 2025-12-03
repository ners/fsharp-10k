namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7077 = Foo of Foo7076 | Bar

[<RequireQualifiedAccess>]
module Foo7077 =
    let foo: Foo7077 = Foo7077.Foo Foo7076.foo
