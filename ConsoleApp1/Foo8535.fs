namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8535 = Foo of Foo8534 | Bar

[<RequireQualifiedAccess>]
module Foo8535 =
    let foo: Foo8535 = Foo8535.Foo Foo8534.foo
