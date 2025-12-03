namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8512 = Foo of Foo8511 | Bar

[<RequireQualifiedAccess>]
module Foo8512 =
    let foo: Foo8512 = Foo8512.Foo Foo8511.foo
