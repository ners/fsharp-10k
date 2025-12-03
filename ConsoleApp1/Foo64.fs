namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo64 = Foo of Foo63 | Bar

[<RequireQualifiedAccess>]
module Foo64 =
    let foo: Foo64 = Foo64.Foo Foo63.foo
