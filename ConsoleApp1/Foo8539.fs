namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8539 = Foo of Foo8538 | Bar

[<RequireQualifiedAccess>]
module Foo8539 =
    let foo: Foo8539 = Foo8539.Foo Foo8538.foo
