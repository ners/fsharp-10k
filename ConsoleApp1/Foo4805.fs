namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4805 = Foo of Foo4804 | Bar

[<RequireQualifiedAccess>]
module Foo4805 =
    let foo: Foo4805 = Foo4805.Foo Foo4804.foo
