namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo226 = Foo of Foo225 | Bar

[<RequireQualifiedAccess>]
module Foo226 =
    let foo: Foo226 = Foo226.Foo Foo225.foo
