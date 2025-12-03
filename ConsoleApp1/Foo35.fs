namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo35 = Foo of Foo34 | Bar

[<RequireQualifiedAccess>]
module Foo35 =
    let foo: Foo35 = Foo35.Foo Foo34.foo
