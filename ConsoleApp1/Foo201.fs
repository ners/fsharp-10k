namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo201 = Foo of Foo200 | Bar

[<RequireQualifiedAccess>]
module Foo201 =
    let foo: Foo201 = Foo201.Foo Foo200.foo
