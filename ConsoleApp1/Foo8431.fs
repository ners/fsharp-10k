namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8431 = Foo of Foo8430 | Bar

[<RequireQualifiedAccess>]
module Foo8431 =
    let foo: Foo8431 = Foo8431.Foo Foo8430.foo
