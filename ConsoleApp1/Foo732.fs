namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo732 = Foo of Foo731 | Bar

[<RequireQualifiedAccess>]
module Foo732 =
    let foo: Foo732 = Foo732.Foo Foo731.foo
