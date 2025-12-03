namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8468 = Foo of Foo8467 | Bar

[<RequireQualifiedAccess>]
module Foo8468 =
    let foo: Foo8468 = Foo8468.Foo Foo8467.foo
