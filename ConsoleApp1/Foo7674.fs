namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7674 = Foo of Foo7673 | Bar

[<RequireQualifiedAccess>]
module Foo7674 =
    let foo: Foo7674 = Foo7674.Foo Foo7673.foo
