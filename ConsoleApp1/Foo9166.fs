namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9166 = Foo of Foo9165 | Bar

[<RequireQualifiedAccess>]
module Foo9166 =
    let foo: Foo9166 = Foo9166.Foo Foo9165.foo
