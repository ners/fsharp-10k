namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8948 = Foo of Foo8947 | Bar

[<RequireQualifiedAccess>]
module Foo8948 =
    let foo: Foo8948 = Foo8948.Foo Foo8947.foo
