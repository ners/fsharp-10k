namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8701 = Foo of Foo8700 | Bar

[<RequireQualifiedAccess>]
module Foo8701 =
    let foo: Foo8701 = Foo8701.Foo Foo8700.foo
