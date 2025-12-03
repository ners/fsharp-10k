namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo173 = Foo of Foo172 | Bar

[<RequireQualifiedAccess>]
module Foo173 =
    let foo: Foo173 = Foo173.Foo Foo172.foo
