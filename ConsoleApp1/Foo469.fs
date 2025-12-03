namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo469 = Foo of Foo468 | Bar

[<RequireQualifiedAccess>]
module Foo469 =
    let foo: Foo469 = Foo469.Foo Foo468.foo
