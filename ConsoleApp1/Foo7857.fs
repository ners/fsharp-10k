namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7857 = Foo of Foo7856 | Bar

[<RequireQualifiedAccess>]
module Foo7857 =
    let foo: Foo7857 = Foo7857.Foo Foo7856.foo
