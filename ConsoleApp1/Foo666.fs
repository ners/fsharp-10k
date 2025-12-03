namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo666 = Foo of Foo665 | Bar

[<RequireQualifiedAccess>]
module Foo666 =
    let foo: Foo666 = Foo666.Foo Foo665.foo
