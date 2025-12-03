namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo178 = Foo of Foo177 | Bar

[<RequireQualifiedAccess>]
module Foo178 =
    let foo: Foo178 = Foo178.Foo Foo177.foo
