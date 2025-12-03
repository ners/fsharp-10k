namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8499 = Foo of Foo8498 | Bar

[<RequireQualifiedAccess>]
module Foo8499 =
    let foo: Foo8499 = Foo8499.Foo Foo8498.foo
