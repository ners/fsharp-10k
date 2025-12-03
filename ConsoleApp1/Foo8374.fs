namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8374 = Foo of Foo8373 | Bar

[<RequireQualifiedAccess>]
module Foo8374 =
    let foo: Foo8374 = Foo8374.Foo Foo8373.foo
