namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8705 = Foo of Foo8704 | Bar

[<RequireQualifiedAccess>]
module Foo8705 =
    let foo: Foo8705 = Foo8705.Foo Foo8704.foo
