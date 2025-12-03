namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo523 = Foo of Foo522 | Bar

[<RequireQualifiedAccess>]
module Foo523 =
    let foo: Foo523 = Foo523.Foo Foo522.foo
