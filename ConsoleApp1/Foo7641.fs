namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7641 = Foo of Foo7640 | Bar

[<RequireQualifiedAccess>]
module Foo7641 =
    let foo: Foo7641 = Foo7641.Foo Foo7640.foo
