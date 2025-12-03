namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8420 = Foo of Foo8419 | Bar

[<RequireQualifiedAccess>]
module Foo8420 =
    let foo: Foo8420 = Foo8420.Foo Foo8419.foo
