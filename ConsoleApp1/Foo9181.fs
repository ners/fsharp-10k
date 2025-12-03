namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9181 = Foo of Foo9180 | Bar

[<RequireQualifiedAccess>]
module Foo9181 =
    let foo: Foo9181 = Foo9181.Foo Foo9180.foo
