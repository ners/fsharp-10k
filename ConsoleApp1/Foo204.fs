namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo204 = Foo of Foo203 | Bar

[<RequireQualifiedAccess>]
module Foo204 =
    let foo: Foo204 = Foo204.Foo Foo203.foo
