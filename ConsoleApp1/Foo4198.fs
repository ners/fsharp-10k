namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4198 = Foo of Foo4197 | Bar

[<RequireQualifiedAccess>]
module Foo4198 =
    let foo: Foo4198 = Foo4198.Foo Foo4197.foo
