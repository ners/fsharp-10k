namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8586 = Foo of Foo8585 | Bar

[<RequireQualifiedAccess>]
module Foo8586 =
    let foo: Foo8586 = Foo8586.Foo Foo8585.foo
