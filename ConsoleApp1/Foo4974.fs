namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4974 = Foo of Foo4973 | Bar

[<RequireQualifiedAccess>]
module Foo4974 =
    let foo: Foo4974 = Foo4974.Foo Foo4973.foo
