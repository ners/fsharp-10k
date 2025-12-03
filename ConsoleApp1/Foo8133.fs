namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8133 = Foo of Foo8132 | Bar

[<RequireQualifiedAccess>]
module Foo8133 =
    let foo: Foo8133 = Foo8133.Foo Foo8132.foo
