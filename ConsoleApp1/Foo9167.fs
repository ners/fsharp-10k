namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9167 = Foo of Foo9166 | Bar

[<RequireQualifiedAccess>]
module Foo9167 =
    let foo: Foo9167 = Foo9167.Foo Foo9166.foo
