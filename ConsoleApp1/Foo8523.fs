namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8523 = Foo of Foo8522 | Bar

[<RequireQualifiedAccess>]
module Foo8523 =
    let foo: Foo8523 = Foo8523.Foo Foo8522.foo
