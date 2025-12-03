namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo999 = Foo of Foo998 | Bar

[<RequireQualifiedAccess>]
module Foo999 =
    let foo: Foo999 = Foo999.Foo Foo998.foo
