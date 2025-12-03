namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8793 = Foo of Foo8792 | Bar

[<RequireQualifiedAccess>]
module Foo8793 =
    let foo: Foo8793 = Foo8793.Foo Foo8792.foo
