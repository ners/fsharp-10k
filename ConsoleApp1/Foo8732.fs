namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8732 = Foo of Foo8731 | Bar

[<RequireQualifiedAccess>]
module Foo8732 =
    let foo: Foo8732 = Foo8732.Foo Foo8731.foo
