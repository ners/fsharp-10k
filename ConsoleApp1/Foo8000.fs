namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8000 = Foo of Foo7999 | Bar

[<RequireQualifiedAccess>]
module Foo8000 =
    let foo: Foo8000 = Foo8000.Foo Foo7999.foo
