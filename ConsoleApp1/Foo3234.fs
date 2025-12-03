namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3234 = Foo of Foo3233 | Bar

[<RequireQualifiedAccess>]
module Foo3234 =
    let foo: Foo3234 = Foo3234.Foo Foo3233.foo
