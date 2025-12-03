namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8566 = Foo of Foo8565 | Bar

[<RequireQualifiedAccess>]
module Foo8566 =
    let foo: Foo8566 = Foo8566.Foo Foo8565.foo
