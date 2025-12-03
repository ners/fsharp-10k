namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8421 = Foo of Foo8420 | Bar

[<RequireQualifiedAccess>]
module Foo8421 =
    let foo: Foo8421 = Foo8421.Foo Foo8420.foo
