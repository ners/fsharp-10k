namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8379 = Foo of Foo8378 | Bar

[<RequireQualifiedAccess>]
module Foo8379 =
    let foo: Foo8379 = Foo8379.Foo Foo8378.foo
