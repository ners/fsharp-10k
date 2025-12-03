namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo407 = Foo of Foo406 | Bar

[<RequireQualifiedAccess>]
module Foo407 =
    let foo: Foo407 = Foo407.Foo Foo406.foo
