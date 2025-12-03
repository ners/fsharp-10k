namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8254 = Foo of Foo8253 | Bar

[<RequireQualifiedAccess>]
module Foo8254 =
    let foo: Foo8254 = Foo8254.Foo Foo8253.foo
