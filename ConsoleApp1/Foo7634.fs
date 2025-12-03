namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7634 = Foo of Foo7633 | Bar

[<RequireQualifiedAccess>]
module Foo7634 =
    let foo: Foo7634 = Foo7634.Foo Foo7633.foo
