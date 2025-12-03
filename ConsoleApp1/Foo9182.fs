namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9182 = Foo of Foo9181 | Bar

[<RequireQualifiedAccess>]
module Foo9182 =
    let foo: Foo9182 = Foo9182.Foo Foo9181.foo
