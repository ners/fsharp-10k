namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8383 = Foo of Foo8382 | Bar

[<RequireQualifiedAccess>]
module Foo8383 =
    let foo: Foo8383 = Foo8383.Foo Foo8382.foo
