namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9234 = Foo of Foo9233 | Bar

[<RequireQualifiedAccess>]
module Foo9234 =
    let foo: Foo9234 = Foo9234.Foo Foo9233.foo
