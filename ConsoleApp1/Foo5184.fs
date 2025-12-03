namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5184 = Foo of Foo5183 | Bar

[<RequireQualifiedAccess>]
module Foo5184 =
    let foo: Foo5184 = Foo5184.Foo Foo5183.foo
