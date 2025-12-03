namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8370 = Foo of Foo8369 | Bar

[<RequireQualifiedAccess>]
module Foo8370 =
    let foo: Foo8370 = Foo8370.Foo Foo8369.foo
