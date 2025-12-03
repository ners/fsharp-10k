namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8356 = Foo of Foo8355 | Bar

[<RequireQualifiedAccess>]
module Foo8356 =
    let foo: Foo8356 = Foo8356.Foo Foo8355.foo
