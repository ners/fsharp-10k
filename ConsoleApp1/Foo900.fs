namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo900 = Foo of Foo899 | Bar

[<RequireQualifiedAccess>]
module Foo900 =
    let foo: Foo900 = Foo900.Foo Foo899.foo
