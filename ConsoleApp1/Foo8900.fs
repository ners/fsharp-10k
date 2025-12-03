namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8900 = Foo of Foo8899 | Bar

[<RequireQualifiedAccess>]
module Foo8900 =
    let foo: Foo8900 = Foo8900.Foo Foo8899.foo
