namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo669 = Foo of Foo668 | Bar

[<RequireQualifiedAccess>]
module Foo669 =
    let foo: Foo669 = Foo669.Foo Foo668.foo
