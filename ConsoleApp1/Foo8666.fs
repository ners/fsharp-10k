namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8666 = Foo of Foo8665 | Bar

[<RequireQualifiedAccess>]
module Foo8666 =
    let foo: Foo8666 = Foo8666.Foo Foo8665.foo
