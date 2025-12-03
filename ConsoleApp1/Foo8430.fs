namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8430 = Foo of Foo8429 | Bar

[<RequireQualifiedAccess>]
module Foo8430 =
    let foo: Foo8430 = Foo8430.Foo Foo8429.foo
