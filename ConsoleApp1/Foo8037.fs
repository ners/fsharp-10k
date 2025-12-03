namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8037 = Foo of Foo8036 | Bar

[<RequireQualifiedAccess>]
module Foo8037 =
    let foo: Foo8037 = Foo8037.Foo Foo8036.foo
