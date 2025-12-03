namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo251 = Foo of Foo250 | Bar

[<RequireQualifiedAccess>]
module Foo251 =
    let foo: Foo251 = Foo251.Foo Foo250.foo
