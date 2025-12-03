namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo960 = Foo of Foo959 | Bar

[<RequireQualifiedAccess>]
module Foo960 =
    let foo: Foo960 = Foo960.Foo Foo959.foo
