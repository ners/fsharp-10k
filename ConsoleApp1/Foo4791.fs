namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4791 = Foo of Foo4790 | Bar

[<RequireQualifiedAccess>]
module Foo4791 =
    let foo: Foo4791 = Foo4791.Foo Foo4790.foo
