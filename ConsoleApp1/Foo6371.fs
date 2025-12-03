namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6371 = Foo of Foo6370 | Bar

[<RequireQualifiedAccess>]
module Foo6371 =
    let foo: Foo6371 = Foo6371.Foo Foo6370.foo
