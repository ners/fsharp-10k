namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7799 = Foo of Foo7798 | Bar

[<RequireQualifiedAccess>]
module Foo7799 =
    let foo: Foo7799 = Foo7799.Foo Foo7798.foo
