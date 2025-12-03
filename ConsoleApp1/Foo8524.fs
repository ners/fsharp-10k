namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8524 = Foo of Foo8523 | Bar

[<RequireQualifiedAccess>]
module Foo8524 =
    let foo: Foo8524 = Foo8524.Foo Foo8523.foo
