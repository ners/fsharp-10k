namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8405 = Foo of Foo8404 | Bar

[<RequireQualifiedAccess>]
module Foo8405 =
    let foo: Foo8405 = Foo8405.Foo Foo8404.foo
