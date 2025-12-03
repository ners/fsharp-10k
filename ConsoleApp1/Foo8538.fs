namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8538 = Foo of Foo8537 | Bar

[<RequireQualifiedAccess>]
module Foo8538 =
    let foo: Foo8538 = Foo8538.Foo Foo8537.foo
