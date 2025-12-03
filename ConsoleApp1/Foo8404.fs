namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8404 = Foo of Foo8403 | Bar

[<RequireQualifiedAccess>]
module Foo8404 =
    let foo: Foo8404 = Foo8404.Foo Foo8403.foo
