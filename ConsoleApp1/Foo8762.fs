namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8762 = Foo of Foo8761 | Bar

[<RequireQualifiedAccess>]
module Foo8762 =
    let foo: Foo8762 = Foo8762.Foo Foo8761.foo
