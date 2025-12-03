namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7856 = Foo of Foo7855 | Bar

[<RequireQualifiedAccess>]
module Foo7856 =
    let foo: Foo7856 = Foo7856.Foo Foo7855.foo
