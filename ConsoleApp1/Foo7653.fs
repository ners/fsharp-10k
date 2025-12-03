namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7653 = Foo of Foo7652 | Bar

[<RequireQualifiedAccess>]
module Foo7653 =
    let foo: Foo7653 = Foo7653.Foo Foo7652.foo
