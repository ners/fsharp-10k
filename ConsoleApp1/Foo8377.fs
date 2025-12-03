namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8377 = Foo of Foo8376 | Bar

[<RequireQualifiedAccess>]
module Foo8377 =
    let foo: Foo8377 = Foo8377.Foo Foo8376.foo
