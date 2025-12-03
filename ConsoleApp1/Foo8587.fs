namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8587 = Foo of Foo8586 | Bar

[<RequireQualifiedAccess>]
module Foo8587 =
    let foo: Foo8587 = Foo8587.Foo Foo8586.foo
