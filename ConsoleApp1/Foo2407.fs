namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2407 = Foo of Foo2406 | Bar

[<RequireQualifiedAccess>]
module Foo2407 =
    let foo: Foo2407 = Foo2407.Foo Foo2406.foo
