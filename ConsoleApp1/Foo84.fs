namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo84 = Foo of Foo83 | Bar

[<RequireQualifiedAccess>]
module Foo84 =
    let foo: Foo84 = Foo84.Foo Foo83.foo
