namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8575 = Foo of Foo8574 | Bar

[<RequireQualifiedAccess>]
module Foo8575 =
    let foo: Foo8575 = Foo8575.Foo Foo8574.foo
