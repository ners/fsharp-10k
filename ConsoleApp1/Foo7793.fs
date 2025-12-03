namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7793 = Foo of Foo7792 | Bar

[<RequireQualifiedAccess>]
module Foo7793 =
    let foo: Foo7793 = Foo7793.Foo Foo7792.foo
