namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8469 = Foo of Foo8468 | Bar

[<RequireQualifiedAccess>]
module Foo8469 =
    let foo: Foo8469 = Foo8469.Foo Foo8468.foo
