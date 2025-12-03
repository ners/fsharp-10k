namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8453 = Foo of Foo8452 | Bar

[<RequireQualifiedAccess>]
module Foo8453 =
    let foo: Foo8453 = Foo8453.Foo Foo8452.foo
