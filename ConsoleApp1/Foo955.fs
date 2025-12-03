namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo955 = Foo of Foo954 | Bar

[<RequireQualifiedAccess>]
module Foo955 =
    let foo: Foo955 = Foo955.Foo Foo954.foo
