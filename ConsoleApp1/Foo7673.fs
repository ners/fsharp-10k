namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7673 = Foo of Foo7672 | Bar

[<RequireQualifiedAccess>]
module Foo7673 =
    let foo: Foo7673 = Foo7673.Foo Foo7672.foo
