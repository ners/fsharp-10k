namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8215 = Foo of Foo8214 | Bar

[<RequireQualifiedAccess>]
module Foo8215 =
    let foo: Foo8215 = Foo8215.Foo Foo8214.foo
