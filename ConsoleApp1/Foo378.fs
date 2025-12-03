namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo378 = Foo of Foo377 | Bar

[<RequireQualifiedAccess>]
module Foo378 =
    let foo: Foo378 = Foo378.Foo Foo377.foo
