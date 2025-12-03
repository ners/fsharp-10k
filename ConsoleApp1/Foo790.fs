namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo790 = Foo of Foo789 | Bar

[<RequireQualifiedAccess>]
module Foo790 =
    let foo: Foo790 = Foo790.Foo Foo789.foo
