namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8335 = Foo of Foo8334 | Bar

[<RequireQualifiedAccess>]
module Foo8335 =
    let foo: Foo8335 = Foo8335.Foo Foo8334.foo
