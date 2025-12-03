namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8628 = Foo of Foo8627 | Bar

[<RequireQualifiedAccess>]
module Foo8628 =
    let foo: Foo8628 = Foo8628.Foo Foo8627.foo
