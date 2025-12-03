namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo14 = Foo of Foo13 | Bar

[<RequireQualifiedAccess>]
module Foo14 =
    let foo: Foo14 = Foo14.Foo Foo13.foo
