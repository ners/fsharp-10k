namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo179 = Foo of Foo178 | Bar

[<RequireQualifiedAccess>]
module Foo179 =
    let foo: Foo179 = Foo179.Foo Foo178.foo
