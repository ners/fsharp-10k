namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4088 = Foo of Foo4087 | Bar

[<RequireQualifiedAccess>]
module Foo4088 =
    let foo: Foo4088 = Foo4088.Foo Foo4087.foo
