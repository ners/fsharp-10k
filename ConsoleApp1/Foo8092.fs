namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8092 = Foo of Foo8091 | Bar

[<RequireQualifiedAccess>]
module Foo8092 =
    let foo: Foo8092 = Foo8092.Foo Foo8091.foo
