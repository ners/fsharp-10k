namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo322 = Foo of Foo321 | Bar

[<RequireQualifiedAccess>]
module Foo322 =
    let foo: Foo322 = Foo322.Foo Foo321.foo
