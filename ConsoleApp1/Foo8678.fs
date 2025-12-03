namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8678 = Foo of Foo8677 | Bar

[<RequireQualifiedAccess>]
module Foo8678 =
    let foo: Foo8678 = Foo8678.Foo Foo8677.foo
