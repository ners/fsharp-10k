namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8344 = Foo of Foo8343 | Bar

[<RequireQualifiedAccess>]
module Foo8344 =
    let foo: Foo8344 = Foo8344.Foo Foo8343.foo
